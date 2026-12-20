using Dapper;
using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class InvissuancehdrDataAccess : IInvissuancehdrDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public InvissuancehdrDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<InvissuancehdrModel?> _01(InvissuancehdrModel m, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();

        var req = (await cn.QueryAsync<InvrequesthdrModel>($"select * from {schema}.InvRequestHdr where Id = @Id", new { Id = m.RequestHdrId })).FirstOrDefault();
        if (req == null || req.Status?.Trim() != "Approved") return null;
        m.ClNumber = req.ClNumber; m.DivId = req.DivId; m.DeptId = req.DeptId; m.SecId = req.SecId; m.EmpNumber = req.EmpNumber;
        m.DocType = InvKinds.Norm(m.DocType);

        await cn.ExecuteAsync($@"insert into {schema}.InvIssuanceHdr (TransNo, DocType, RequestHdrId, DocDate, ClNumber, DivId, DeptId, SecId, EmpNumber, Remarks, Status, UserId, LogDate)
                                 select ifnull(max(TransNo), 0) + 1, @DocType, @RequestHdrId, @DocDate, @ClNumber, coalesce(@DivId, 0), @DeptId, @SecId, @EmpNumber, @Remarks, 'New', @UserId, @LogDate
                                 from {schema}.InvIssuanceHdr where coalesce(DocType, 'I') = @DocType", m);

        var id = await cn.ExecuteScalarAsync<int>("select last_insert_id()");
        var res = await cn.QueryAsync<InvissuancehdrModel>($"select * from {schema}.InvIssuanceHdr where Id = @Id", new { Id = id });
        return res.FirstOrDefault();
    }

    public async Task<List<InvissuancehdrModel>> _02(string? schema, string? pisSchema, string? conn, string? docType = null)
    {
        string? sql = $@"select h.*, coalesce((select sum(coalesce(x.Qty, 0) - coalesce(x.QtyReturned, 0)) from {schema}.InvIssuanceDtl x where x.IssuanceHdrId = h.Id), 0) QtyOut, c.CLNAME ClName, dv.Name DivName, d.Name DeptName, s.Name SecName,
                                trim(concat_ws(' ', trim(e.EMPFIRSTNM), trim(e.EMPLASTNM))) EmpName, q.TransNo RequestTransNo,
                                u.LoginName PostedByName, v.LoginName VoidByName
                         from {schema}.InvIssuanceHdr h
                         left join {schema}.InvRequestHdr q on q.Id = h.RequestHdrId
                         left join {schema}.client c on c.CLNUMBER = h.ClNumber
                         left join {pisSchema}.rdivision dv on dv.Id = h.DivId
                         left join {pisSchema}.rdepartment d on d.Id = h.DeptId
                         left join {pisSchema}.rsection s on s.Id = h.SecId
                         left join {schema}.empmas e on e.EMPNUMBER = h.EmpNumber
                         left join main.users u on u.Id = h.PostedBy
                         left join main.users v on v.Id = h.VoidBy
                         where coalesce(h.DocType, 'I') = @DocType
                         order by h.Id";
        var data = await _sql.FetchData<InvissuancehdrModel, dynamic>(sql, new { DocType = InvKinds.Norm(docType) }, conn);
        return data ?? new List<InvissuancehdrModel>();
    }

    public async Task<InvissuancehdrModel?> _02ById(int? id, string? schema, string? conn)
    {
        string? sql = $"select * from {schema}.InvIssuanceHdr where Id = @Id";
        var data = await _sql.FetchData<InvissuancehdrModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task _03(int? id, InvissuancehdrModel m, string? schema, string? conn)
    {
        string? sql = $@"update {schema}.InvIssuanceHdr set DocDate = @DocDate, Remarks = @Remarks where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id, m.DocDate, m.Remarks }, conn);
    }

    private static string ReleaseSql(string? schema) => $@"update {schema}.InvReceivingDtl r
                                 join {schema}.InvIssuanceDtl d on d.ReceivingDtlId = r.Id and d.IssuanceHdrId = @Id
                                 set r.QtyReserved = greatest(coalesce(r.QtyReserved, 0) - d.Qty, 0)";

    private static string IssuedBackSql(string? schema) => $@"update {schema}.InvReceivingDtl r
                                 join {schema}.InvIssuanceDtl d on d.ReceivingDtlId = r.Id and d.IssuanceHdrId = @Id
                                 set r.QtyIssued = greatest(coalesce(r.QtyIssued, 0) - d.Qty, 0)";

    private static string StockSql(string? schema, string sign) => $@"update {schema}.InvItems i
                                 join (select InvItemId, sum(Qty) q from {schema}.InvIssuanceDtl where IssuanceHdrId = @Id group by InvItemId) d on d.InvItemId = i.Id
                                 set i.stock = coalesce(i.stock, 0) {sign} d.q
                                 where i.MonitorInv = 1";

    private static string ReqIssuedSql(string? schema, string sign) => $@"update {schema}.InvRequestDtl q
                                 join (select RequestDtlId, sum(Qty) t from {schema}.InvIssuanceDtl where IssuanceHdrId = @Id group by RequestDtlId) d on d.RequestDtlId = q.Id
                                 set q.QtyIssued = greatest(coalesce(q.QtyIssued, 0) {sign} d.t, 0)";

    private static async Task SyncRequestStatus(System.Data.IDbConnection cn, System.Data.IDbTransaction tx, int? id, string? schema)
    {
        await cn.ExecuteAsync($@"update {schema}.InvRequestHdr r join {schema}.InvIssuanceHdr h on h.RequestHdrId = r.Id and h.Id = @Id
                                 set r.Status = case when r.Status in ('Approved', 'Issued') and not exists
                                     (select 1 from {schema}.InvRequestDtl d where d.RequestHdrId = r.Id and coalesce(d.QtyIssued, 0) < d.Qty) then 'Issued'
                                     when r.Status = 'Issued' then 'Approved' else r.Status end", new { Id = id }, tx);
    }

    private static async Task<bool> HasReturns(System.Data.IDbConnection cn, System.Data.IDbTransaction tx, int? id, string? schema)
        => await cn.ExecuteScalarAsync<int>($"select count(*) from {schema}.InvIssuanceDtl where IssuanceHdrId = @Id and coalesce(QtyReturned, 0) > 0", new { Id = id }, tx) > 0;

    public async Task<(bool Ok, string Msg)> _04Delete(int? id, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();

        var status = (await cn.QueryAsync<string?>($"select Status from {schema}.InvIssuanceHdr where Id = @Id for update", new { Id = id }, tx)).FirstOrDefault()?.Trim();
        if (status == null) return (false, "Issuance not found.");
        if (status != "New") return (false, "Only a New issuance can be deleted.");

        await cn.ExecuteAsync(ReleaseSql(schema), new { Id = id }, tx);
        await cn.ExecuteAsync($"delete from {schema}.InvIssuanceDtl where IssuanceHdrId = @Id", new { Id = id }, tx);
        await cn.ExecuteAsync($"delete from {schema}.InvIssuanceHdr where Id = @Id", new { Id = id }, tx);

        tx.Commit();
        return (true, "Issuance deleted.");
    }

    public async Task<(bool Ok, string Msg)> _05Post(int? id, int? userId, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();

        var status = (await cn.QueryAsync<string?>($"select Status from {schema}.InvIssuanceHdr where Id = @Id for update", new { Id = id }, tx)).FirstOrDefault()?.Trim();
        if (status == null) return (false, "Issuance not found.");
        if (status != "New") return (false, "Only a New issuance can be posted.");

        var lines = await cn.ExecuteScalarAsync<int>($"select count(*) from {schema}.InvIssuanceDtl where IssuanceHdrId = @Id", new { Id = id }, tx);
        if (lines == 0) return (false, "Add at least one item before posting.");

        var short_ = await cn.ExecuteScalarAsync<int>($@"select count(*) from {schema}.InvItems i
                                 join (select InvItemId, sum(Qty) q from {schema}.InvIssuanceDtl where IssuanceHdrId = @Id group by InvItemId) d on d.InvItemId = i.Id
                                 where i.MonitorInv = 1 and coalesce(i.stock, 0) < d.q", new { Id = id }, tx);
        if (short_ > 0) return (false, "Not enough stock to post this issuance.");

        await cn.ExecuteAsync($@"update {schema}.InvReceivingDtl r
                                 join {schema}.InvIssuanceDtl d on d.ReceivingDtlId = r.Id and d.IssuanceHdrId = @Id
                                 set r.QtyReserved = greatest(coalesce(r.QtyReserved, 0) - d.Qty, 0), r.QtyIssued = coalesce(r.QtyIssued, 0) + d.Qty", new { Id = id }, tx);
        await cn.ExecuteAsync(StockSql(schema, "-"), new { Id = id }, tx);
        await cn.ExecuteAsync(ReqIssuedSql(schema, "+"), new { Id = id }, tx);
        await SyncRequestStatus(cn, tx, id, schema);
        await cn.ExecuteAsync($"update {schema}.InvIssuanceHdr set Status = 'Posted', PostedDate = @Now, PostedBy = @UserId where Id = @Id", new { Id = id, UserId = userId ?? 0, Now = DateTime.Now }, tx);

        tx.Commit();
        return (true, "Issuance posted. Stock updated.");
    }

    public async Task<(bool Ok, string Msg)> _06Unpost(int? id, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();

        var status = (await cn.QueryAsync<string?>($"select Status from {schema}.InvIssuanceHdr where Id = @Id for update", new { Id = id }, tx)).FirstOrDefault()?.Trim();
        if (status == null) return (false, "Issuance not found.");
        if (status != "Posted") return (false, "This issuance is not posted.");
        if (await HasReturns(cn, tx, id, schema)) return (false, "Items were already returned. Void the returns first.");

        await cn.ExecuteAsync($@"update {schema}.InvReceivingDtl r
                                 join {schema}.InvIssuanceDtl d on d.ReceivingDtlId = r.Id and d.IssuanceHdrId = @Id
                                 set r.QtyIssued = greatest(coalesce(r.QtyIssued, 0) - d.Qty, 0), r.QtyReserved = coalesce(r.QtyReserved, 0) + d.Qty", new { Id = id }, tx);
        await cn.ExecuteAsync(StockSql(schema, "+"), new { Id = id }, tx);
        await cn.ExecuteAsync(ReqIssuedSql(schema, "-"), new { Id = id }, tx);
        await SyncRequestStatus(cn, tx, id, schema);
        await cn.ExecuteAsync($"update {schema}.InvIssuanceHdr set Status = 'New', PostedDate = null, PostedBy = 0 where Id = @Id", new { Id = id }, tx);

        tx.Commit();
        return (true, "Issuance unposted. Stock restored.");
    }

    public async Task<(bool Ok, string Msg)> _07Void(int? id, int? userId, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();

        var status = (await cn.QueryAsync<string?>($"select Status from {schema}.InvIssuanceHdr where Id = @Id for update", new { Id = id }, tx)).FirstOrDefault()?.Trim();
        if (status == null) return (false, "Issuance not found.");
        if (status == "Void") return (false, "This issuance is already void.");
        if (await HasReturns(cn, tx, id, schema)) return (false, "Items were already returned. Void the returns first.");

        if (status == "Posted")
        {
            await cn.ExecuteAsync(IssuedBackSql(schema), new { Id = id }, tx);
            await cn.ExecuteAsync(StockSql(schema, "+"), new { Id = id }, tx);
            await cn.ExecuteAsync(ReqIssuedSql(schema, "-"), new { Id = id }, tx);
            await SyncRequestStatus(cn, tx, id, schema);
        }
        else await cn.ExecuteAsync(ReleaseSql(schema), new { Id = id }, tx);

        await cn.ExecuteAsync($"update {schema}.InvIssuanceHdr set Status = 'Void', VoidDate = @Now, VoidBy = @UserId where Id = @Id", new { Id = id, UserId = userId ?? 0, Now = DateTime.Now }, tx);

        tx.Commit();
        return (true, status == "Posted" ? "Issuance voided. Stock restored." : "Issuance voided.");
    }
}

public interface IInvissuancehdrDataAccess
{
    Task<InvissuancehdrModel?> _01(InvissuancehdrModel m, string? schema, string? conn);
    Task<List<InvissuancehdrModel>> _02(string? schema, string? pisSchema, string? conn, string? docType = null);
    Task<InvissuancehdrModel?> _02ById(int? id, string? schema, string? conn);
    Task _03(int? id, InvissuancehdrModel m, string? schema, string? conn);
    Task<(bool Ok, string Msg)> _04Delete(int? id, string? schema, string? conn);
    Task<(bool Ok, string Msg)> _05Post(int? id, int? userId, string? schema, string? conn);
    Task<(bool Ok, string Msg)> _06Unpost(int? id, string? schema, string? conn);
    Task<(bool Ok, string Msg)> _07Void(int? id, int? userId, string? schema, string? conn);
}
