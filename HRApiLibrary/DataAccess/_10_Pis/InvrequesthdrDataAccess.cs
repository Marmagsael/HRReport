using Dapper;
using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class InvrequesthdrDataAccess : IInvrequesthdrDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public InvrequesthdrDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    private static string EmpNameOfUser(string? schema, string? pisSchema, string col, string fallback) => $@"coalesce((select trim(concat_ws(' ', trim(o.EMPLASTNM), trim(o.EMPFIRSTNM)))
                                    from {pisSchema}.empmas p join {schema}.empmas o on trim(o.EMPNUMBER) = trim(p.EmpNumber)
                                    where p.SystemId = {col} limit 1), {fallback})";

    private static string Select(string? schema, string? pisSchema) => $@"select h.*, c.CLNAME ClName, dv.Name DivName, d.Name DeptName, s.Name SecName,
                                trim(concat_ws(' ', trim(e.EMPFIRSTNM), trim(e.EMPLASTNM))) EmpName,
                                coalesce((select trim(concat_ws(' ', trim(rq.EMPLASTNM), trim(rq.EMPFIRSTNM))) from {schema}.empmas rq where trim(rq.EMPNUMBER) = trim(h.RequestedEmpNumber) limit 1), {EmpNameOfUser(schema, pisSchema, "h.RequestedBy", "u.LoginName")}) RequestedByName, {EmpNameOfUser(schema, pisSchema, "h.ApprovedBy", "a.LoginName")} ApprovedByName,
                                trim(concat_ws(' ', trim(ae.EMPLASTNM), trim(ae.EMPFIRSTNM))) ApproverName
                         from {schema}.InvRequestHdr h
                         left join {schema}.client c on c.CLNUMBER = h.ClNumber
                         left join {pisSchema}.rdivision dv on dv.Id = h.DivId
                         left join {pisSchema}.rdepartment d on d.Id = h.DeptId
                         left join {pisSchema}.rsection s on s.Id = h.SecId
                         left join {schema}.empmas e on e.EMPNUMBER = h.EmpNumber
                         left join main.users u on u.Id = h.RequestedBy
                         left join main.users a on a.Id = h.ApprovedBy
                         left join {schema}.InvApprover ap on ap.Id = h.ApproverId
                         left join {schema}.empmas ae on ae.EMPNUMBER = ap.EmpNumber";

    public async Task<InvrequesthdrModel?> _01(InvrequesthdrModel m, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        await cn.ExecuteAsync($@"insert into {schema}.InvRequestHdr (TransNo, DocDate, ClNumber, DivId, DeptId, SecId, EmpNumber, Remarks, Status, RequestedBy, RequestedEmpNumber, LogDate, ApproverId)
                                 select ifnull(max(TransNo), 0) + 1, @DocDate, @ClNumber, coalesce(@DivId, 0), @DeptId, @SecId, @EmpNumber, @Remarks, 'New', @RequestedBy, nullif(trim(@RequestedEmpNumber), ''), @LogDate, coalesce(@ApproverId, 0)
                                 from {schema}.InvRequestHdr", m);
        var id = await cn.ExecuteScalarAsync<int>("select last_insert_id()");
        return (await cn.QueryAsync<InvrequesthdrModel>($"select * from {schema}.InvRequestHdr where Id = @Id", new { Id = id })).FirstOrDefault();
    }

    public async Task<List<InvrequesthdrModel>> _02(string? schema, string? pisSchema, string? conn)
    {
        var data = await _sql.FetchData<InvrequesthdrModel, dynamic>(Select(schema, pisSchema) + " order by h.Id", new { }, conn);
        return data ?? new List<InvrequesthdrModel>();
    }

    public async Task<List<InvrequesthdrModel>> _02Approved(string? schema, string? pisSchema, string? conn, bool? accountable = null)
    {
        var kind = accountable.HasValue
            ? $@" and exists (select 1 from {schema}.InvRequestDtl q join {schema}.InvItems i on i.Id = q.InvItemId
                              where q.RequestHdrId = h.Id and coalesce(q.Qty, 0) - coalesce(q.QtyIssued, 0) > 0 and {InvKinds.ItemFilter(schema, "i", accountable.Value)})"
            : "";
        var data = await _sql.FetchData<InvrequesthdrModel, dynamic>(Select(schema, pisSchema) + " where h.Status = 'Approved'" + kind + " order by h.Id", new { }, conn);
        return data ?? new List<InvrequesthdrModel>();
    }

    public async Task _03(int? id, InvrequesthdrModel m, string? schema, string? conn)
    {
        string? sql = $@"update {schema}.InvRequestHdr set DocDate = @DocDate, ClNumber = @ClNumber, DivId = coalesce(@DivId, 0), DeptId = @DeptId, SecId = @SecId,
                                EmpNumber = @EmpNumber, Remarks = @Remarks, ApproverId = coalesce(@ApproverId, 0) where Id = @Id and Status in ('New', 'Rejected')";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id, m.DocDate, m.ClNumber, m.DivId, m.DeptId, m.SecId, m.EmpNumber, m.Remarks, m.ApproverId }, conn);
    }

    private async Task<string?> StatusOf(System.Data.IDbConnection cn, System.Data.IDbTransaction tx, int? id, string? schema)
        => (await cn.QueryAsync<string?>($"select Status from {schema}.InvRequestHdr where Id = @Id for update", new { Id = id }, tx)).FirstOrDefault()?.Trim();

    public async Task<(bool Ok, string Msg)> _04Delete(int? id, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();
        var st = await StatusOf(cn, tx, id, schema);
        if (st == null) return (false, "Request not found.");
        if (st != "New") return (false, "Only a New request can be deleted.");
        await cn.ExecuteAsync($"delete from {schema}.InvRequestDtl where RequestHdrId = @Id", new { Id = id }, tx);
        await cn.ExecuteAsync($"delete from {schema}.InvRequestHdr where Id = @Id", new { Id = id }, tx);
        tx.Commit();
        return (true, "Request deleted.");
    }

    private static string MyApproverIds(string? schema, string? pisSchema) => $@"select a.Id from {schema}.InvApprover a
                         join {pisSchema}.empmas e on trim(e.EmpNumber) = trim(a.EmpNumber)
                         where a.Active = 1 and e.SystemId = @UserId";

    public async Task<List<InvapproverModel>> _02Selectable(int? userId, string? schema, string? pisSchema, string? conn)
    {
        string? sql = $@"select a.Id, trim(a.EmpNumber) EmpNumber, a.Active, a.UserId, a.LogDate,
                                trim(concat_ws(' ', trim(e.EMPLASTNM), trim(e.EMPFIRSTNM))) EmpName
                         from {schema}.InvApprover a left join {schema}.empmas e on e.EMPNUMBER = a.EmpNumber
                         where a.Active = 1 and a.Id not in ({MyApproverIds(schema, pisSchema)})
                         order by e.EMPLASTNM, e.EMPFIRSTNM";
        var data = await _sql.FetchData<InvapproverModel, dynamic>(sql, new { UserId = userId }, conn);
        return data ?? new List<InvapproverModel>();
    }

    public async Task<(bool Ok, string Msg)> _05Submit(int? id, string? schema, string? pisSchema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();
        var st = await StatusOf(cn, tx, id, schema);
        if (st == null) return (false, "Request not found.");
        if (st != "New" && st != "Rejected") return (false, "Only a New or Rejected request can be submitted.");
        var lines = await cn.ExecuteScalarAsync<int>($"select count(*) from {schema}.InvRequestDtl where RequestHdrId = @Id", new { Id = id }, tx);
        if (lines == 0) return (false, "Add at least one item before submitting.");
        var h = (await cn.QueryAsync<InvrequesthdrModel>($"select ApproverId, RequestedBy from {schema}.InvRequestHdr where Id = @Id", new { Id = id }, tx)).FirstOrDefault();
        if ((h?.ApproverId ?? 0) == 0) return (false, "Select the approver before submitting.");
        var ok = await cn.ExecuteScalarAsync<int>($@"select count(*) from {schema}.InvApprover a where a.Id = @Ap and a.Active = 1 and a.Id not in ({MyApproverIds(schema, pisSchema)})",
            new { Ap = h!.ApproverId, UserId = h.RequestedBy }, tx);
        if (ok == 0) return (false, "The selected approver is not available. Choose another approver.");
        await cn.ExecuteAsync($"update {schema}.InvRequestHdr set Status = 'For Approval', SubmittedDate = @Now, RejectReason = '' where Id = @Id", new { Id = id, Now = DateTime.Now }, tx);
        tx.Commit();
        return (true, "Request submitted for approval.");
    }

    public async Task<bool> _09IsApprover(int? userId, string? schema, string? pisSchema, string? conn)
    {
        string? sql = $@"select count(*) from {schema}.InvApprover a
                         join {pisSchema}.empmas e on trim(e.EmpNumber) = trim(a.EmpNumber)
                         where a.Active = 1 and e.SystemId = @UserId";
        var r = await _sql.FetchData<int, dynamic>(sql, new { UserId = userId }, conn);
        return (r?.FirstOrDefault() ?? 0) > 0;
    }

    public async Task<List<InvrequesthdrModel>> _02ForApproval(int? userId, string? schema, string? pisSchema, string? conn)
    {
        if (!await _09IsApprover(userId, schema, pisSchema, conn)) return new List<InvrequesthdrModel>();
        var data = await _sql.FetchData<InvrequesthdrModel, dynamic>(Select(schema, pisSchema) +
            $" where h.Status = 'For Approval' and coalesce(h.RequestedBy, 0) <> @UserId and (coalesce(h.ApproverId, 0) = 0 or h.ApproverId in ({MyApproverIds(schema, pisSchema)})) order by h.Id", new { UserId = userId }, conn);
        return data ?? new List<InvrequesthdrModel>();
    }

    private static async Task<string?> Gate(System.Data.IDbConnection cn, System.Data.IDbTransaction tx, int? id, int? userId, string? schema, string? pisSchema)
    {
        var h = (await cn.QueryAsync<InvrequesthdrModel>($"select ApproverId, RequestedBy from {schema}.InvRequestHdr where Id = @Id", new { Id = id }, tx)).FirstOrDefault();
        if (h == null) return "Request not found.";
        if ((h.RequestedBy ?? 0) == (userId ?? -1)) return "You cannot approve or reject your own request.";
        if ((h.ApproverId ?? 0) > 0)
        {
            var mine = await cn.ExecuteScalarAsync<int>($"select count(*) from ({MyApproverIds(schema, pisSchema)}) m where m.Id = @Ap", new { UserId = userId, Ap = h.ApproverId }, tx);
            if (mine == 0) return "This request is assigned to another approver.";
        }
        return null;
    }

    public async Task<(bool Ok, string Msg)> _06Approve(int? id, int? userId, string? schema, string? pisSchema, string? conn)
    {
        if (!await _09IsApprover(userId, schema, pisSchema, conn)) return (false, "You are not in the approver list.");
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();
        var st = await StatusOf(cn, tx, id, schema);
        if (st == null) return (false, "Request not found.");
        if (st != "For Approval") return (false, "Only a request for approval can be approved.");
        var gate = await Gate(cn, tx, id, userId, schema, pisSchema);
        if (gate != null) return (false, gate);
        await cn.ExecuteAsync($"update {schema}.InvRequestHdr set Status = 'Approved', ApprovedBy = @UserId, ApprovedDate = @Now where Id = @Id", new { Id = id, UserId = userId ?? 0, Now = DateTime.Now }, tx);
        tx.Commit();
        return (true, "Request approved.");
    }

    public async Task<(bool Ok, string Msg)> _07Reject(int? id, int? userId, string? reason, string? schema, string? pisSchema, string? conn)
    {
        if (!await _09IsApprover(userId, schema, pisSchema, conn)) return (false, "You are not in the approver list.");
        if (string.IsNullOrWhiteSpace(reason)) return (false, "Enter the reason for rejection.");
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();
        var st = await StatusOf(cn, tx, id, schema);
        if (st == null) return (false, "Request not found.");
        if (st != "For Approval") return (false, "Only a request for approval can be rejected.");
        var gate = await Gate(cn, tx, id, userId, schema, pisSchema);
        if (gate != null) return (false, gate);
        await cn.ExecuteAsync($"update {schema}.InvRequestHdr set Status = 'Rejected', ApprovedBy = @UserId, ApprovedDate = @Now, RejectReason = @Reason where Id = @Id", new { Id = id, UserId = userId ?? 0, Now = DateTime.Now, Reason = reason!.Trim() }, tx);
        tx.Commit();
        return (true, "Request rejected.");
    }

    public async Task<(bool Ok, string Msg)> _08Cancel(int? id, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();
        var st = await StatusOf(cn, tx, id, schema);
        if (st == null) return (false, "Request not found.");
        if (st == "Cancelled" || st == "Issued") return (false, $"A {st.ToLower()} request cannot be cancelled.");
        var used = await cn.ExecuteScalarAsync<int>($"select count(*) from {schema}.InvIssuanceHdr where RequestHdrId = @Id and Status <> 'Void'", new { Id = id }, tx);
        if (used > 0) return (false, "Cannot cancel: there are issuances for this request.");
        await cn.ExecuteAsync($"update {schema}.InvRequestHdr set Status = 'Cancelled' where Id = @Id", new { Id = id }, tx);
        tx.Commit();
        return (true, "Request cancelled.");
    }
}

public interface IInvrequesthdrDataAccess
{
    Task<InvrequesthdrModel?> _01(InvrequesthdrModel m, string? schema, string? conn);
    Task<List<InvrequesthdrModel>> _02(string? schema, string? pisSchema, string? conn);
    Task<List<InvrequesthdrModel>> _02Approved(string? schema, string? pisSchema, string? conn, bool? accountable = null);
    Task _03(int? id, InvrequesthdrModel m, string? schema, string? conn);
    Task<(bool Ok, string Msg)> _04Delete(int? id, string? schema, string? conn);
    Task<(bool Ok, string Msg)> _05Submit(int? id, string? schema, string? pisSchema, string? conn);
    Task<List<InvapproverModel>> _02Selectable(int? userId, string? schema, string? pisSchema, string? conn);
    Task<List<InvrequesthdrModel>> _02ForApproval(int? userId, string? schema, string? pisSchema, string? conn);
    Task<(bool Ok, string Msg)> _06Approve(int? id, int? userId, string? schema, string? pisSchema, string? conn);
    Task<(bool Ok, string Msg)> _07Reject(int? id, int? userId, string? reason, string? schema, string? pisSchema, string? conn);
    Task<(bool Ok, string Msg)> _08Cancel(int? id, string? schema, string? conn);
    Task<bool> _09IsApprover(int? userId, string? schema, string? pisSchema, string? conn);
}
