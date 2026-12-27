using Dapper;
using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class InvadjustmentDataAccess : IInvadjustmentDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public InvadjustmentDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    private static string EmpNameOfUser(string? schema, string? pisSchema, string col, string fallback) => $@"coalesce((select trim(concat_ws(' ', trim(o.EMPLASTNM), trim(o.EMPFIRSTNM)))
                                    from {pisSchema}.empmas p join {schema}.empmas o on trim(o.EMPNUMBER) = trim(p.EmpNumber)
                                    where p.SystemId = {col} limit 1), {fallback})";

    private static string Select(string? schema, string? pisSchema) => $@"select h.*,
                                (select coalesce(sum(x.Qty), 0) from {schema}.InvAdjustmentDtl x where x.AdjustmentHdrId = h.Id) NetQty,
                                {EmpNameOfUser(schema, pisSchema, "h.CreatedBy", "u.LoginName")} CreatedByName, {EmpNameOfUser(schema, pisSchema, "h.ApprovedBy", "a.LoginName")} ApprovedByName,
                                trim(concat_ws(' ', trim(ae.EMPLASTNM), trim(ae.EMPFIRSTNM))) ApproverName
                         from {schema}.InvAdjustmentHdr h
                         left join main.users u on u.Id = h.CreatedBy
                         left join main.users a on a.Id = h.ApprovedBy
                         left join {schema}.InvApprover ap on ap.Id = h.ApproverId
                         left join {schema}.empmas ae on ae.EMPNUMBER = ap.EmpNumber";

    private static string LotAvail(string? schema) => $@"select d.Id, d.up, d.SerialNo, d.TagNo, (coalesce(d.qtyRcvd, 0) - coalesce(d.QtyIssued, 0) - coalesce(d.QtyReserved, 0)) Available
                         from {schema}.InvReceivingDtl d
                         left join {schema}.InvReceivingHdr h on h.Id = d.ReceivingHdrId
                         where d.InvItemId = @Item and (d.ReceivingHdrId = 0 or h.Status = 'Posted')
                         order by coalesce(h.DocDate, '1900-01-01'), d.ReceivingHdrId, d.Id for update";

    public async Task<InvadjustmenthdrModel?> _01(InvadjustmenthdrModel m, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        await cn.ExecuteAsync($@"insert into {schema}.InvAdjustmentHdr (TransNo, DocDate, Reason, CountType, Remarks, Status, ApproverId, CreatedBy, LogDate)
                                 select ifnull(max(TransNo), 0) + 1, @DocDate, @Reason, coalesce(@CountType, 'Non-blind'), @Remarks, 'New', coalesce(@ApproverId, 0), @CreatedBy, @LogDate
                                 from {schema}.InvAdjustmentHdr", m);
        var id = await cn.ExecuteScalarAsync<int>("select last_insert_id()");
        return (await cn.QueryAsync<InvadjustmenthdrModel>($"select * from {schema}.InvAdjustmentHdr where Id = @Id", new { Id = id })).FirstOrDefault();
    }

    public async Task<List<InvadjustmenthdrModel>> _02(string? schema, string? pisSchema, string? conn)
    {
        var data = await _sql.FetchData<InvadjustmenthdrModel, dynamic>(Select(schema, pisSchema) + " order by h.Id", new { }, conn);
        return data ?? new List<InvadjustmenthdrModel>();
    }

    public async Task _03(int? id, InvadjustmenthdrModel m, string? schema, string? conn)
    {
        string? sql = $@"update {schema}.InvAdjustmentHdr set DocDate = @DocDate, Reason = @Reason, CountType = coalesce(@CountType, 'Non-blind'), Remarks = @Remarks, ApproverId = coalesce(@ApproverId, 0)
                         where Id = @Id and Status in ('New', 'Rejected')";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id, m.DocDate, m.Reason, m.CountType, m.Remarks, m.ApproverId }, conn);
    }

    private async Task<string?> StatusOf(System.Data.IDbConnection cn, System.Data.IDbTransaction tx, int? id, string? schema)
        => (await cn.QueryAsync<string?>($"select Status from {schema}.InvAdjustmentHdr where Id = @Id for update", new { Id = id }, tx)).FirstOrDefault()?.Trim();

    private static async Task ReleaseReserved(System.Data.IDbConnection cn, System.Data.IDbTransaction tx, int? id, string? schema, string? where = null)
        => await cn.ExecuteAsync($@"update {schema}.InvReceivingDtl r join {schema}.InvAdjustmentDtl d on d.ReceivingDtlId = r.Id and d.AdjustmentHdrId = @Id and d.Qty < 0 {where}
                                    set r.QtyReserved = greatest(coalesce(r.QtyReserved, 0) + d.Qty, 0)", new { Id = id }, tx);

    public async Task<List<InvadjustmentdtlModel>> _02Lines(int? hdrId, string? schema, string? conn)
    {
        string? sql = $@"select d.*, i.itemname ItemName, i.uom ItemUom, h.TransNo RcvTransNo
                         from {schema}.InvAdjustmentDtl d
                         left join {schema}.InvItems i on i.Id = d.InvItemId
                         left join {schema}.InvReceivingDtl r on r.Id = d.ReceivingDtlId
                         left join {schema}.InvReceivingHdr h on h.Id = r.ReceivingHdrId
                         where d.AdjustmentHdrId = @Id order by d.InvItemId, d.Id";
        var data = await _sql.FetchData<InvadjustmentdtlModel, dynamic>(sql, new { Id = hdrId }, conn);
        return data ?? new List<InvadjustmentdtlModel>();
    }

    public async Task<decimal> _02Stock(int? itemId, string? schema, string? conn)
    {
        var r = await _sql.FetchData<decimal, dynamic>($"select coalesce(stock, 0) from {schema}.InvItems where Id = @Id", new { Id = itemId }, conn);
        return r?.FirstOrDefault() ?? 0m;
    }

    public async Task<(bool Ok, string Msg)> _01AddLine(int? hdrId, int? itemId, decimal qty, string? schema, string? conn)
    {
        if (qty == 0) return (false, "Enter the quantity to add or remove.");
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();

        var st = await StatusOf(cn, tx, hdrId, schema);
        if (st == null) return (false, "Adjustment not found.");
        if (st != "New" && st != "Rejected") return (false, "Items can only be changed on a New or Rejected adjustment.");

        var item = (await cn.QueryAsync<(int Id, int? MonitorInv, decimal? Stock)>($@"select i.Id, i.MonitorInv, i.stock from {schema}.InvItems i
                                 where i.Id = @Id and {InvKinds.ItemFilter(schema, "i", false)} for update", new { Id = itemId }, tx)).FirstOrDefault();
        if (item.Id == 0) return (false, "This item cannot be adjusted here. Semi-expendable and non-expendable items are handled in Accountability.");
        if ((item.MonitorInv ?? 0) != 1) return (false, "This item is not monitored for inventory.");
        var dup = await cn.ExecuteScalarAsync<int>($"select count(*) from {schema}.InvAdjustmentDtl where AdjustmentHdrId = @H and InvItemId = @I", new { H = hdrId, I = itemId }, tx);
        if (dup > 0) return (false, "This item is already in the adjustment. Remove it first to change the quantity.");

        var before = item.Stock ?? 0;
        if (qty > 0)
        {
            await cn.ExecuteAsync($"insert into {schema}.InvAdjustmentDtl (AdjustmentHdrId, InvItemId, Qty, QtyBefore, ReceivingDtlId) values (@H, @I, @Q, @B, 0)",
                new { H = hdrId, I = itemId, Q = qty, B = before }, tx);
        }
        else
        {
            var need = -qty;
            var lots = (await cn.QueryAsync<(int Id, decimal? up, string? SerialNo, string? TagNo, decimal? Available)>(LotAvail(schema), new { Item = itemId }, tx))
                       .Where(x => (x.Available ?? 0) > 0).ToList();
            var remaining = need;
            foreach (var lot in lots)
            {
                if (remaining <= 0) break;
                var take = Math.Min(remaining, lot.Available ?? 0);
                await cn.ExecuteAsync($@"insert into {schema}.InvAdjustmentDtl (AdjustmentHdrId, InvItemId, Qty, QtyBefore, ReceivingDtlId, up, SerialNo, TagNo)
                                         values (@H, @I, @Q, @B, @Lot, @Up, @Sn, @Tag)",
                    new { H = hdrId, I = itemId, Q = -take, B = before, Lot = lot.Id, Up = lot.up ?? 0, Sn = lot.SerialNo?.Trim() ?? "", Tag = lot.TagNo?.Trim() ?? "" }, tx);
                await cn.ExecuteAsync($"update {schema}.InvReceivingDtl set QtyReserved = coalesce(QtyReserved, 0) + @Q where Id = @Lot", new { Q = take, Lot = lot.Id }, tx);
                remaining -= take;
            }
            if (remaining > 0) return (false, $"Only {need - remaining:N2} is available to remove. The rest is reserved by other documents.");
        }
        tx.Commit();
        return (true, "Item added.");
    }

    public async Task<(bool Ok, string Msg)> _04RemoveItem(int? hdrId, int? itemId, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();
        var st = await StatusOf(cn, tx, hdrId, schema);
        if (st == null) return (false, "Adjustment not found.");
        if (st != "New" && st != "Rejected") return (false, "Items can only be removed from a New or Rejected adjustment.");
        await ReleaseReserved(cn, tx, hdrId, schema, "and d.InvItemId = @Item");
        await cn.ExecuteAsync($"delete from {schema}.InvAdjustmentDtl where AdjustmentHdrId = @Id and InvItemId = @Item", new { Id = hdrId, Item = itemId }, tx);
        tx.Commit();
        return (true, "Item removed.");
    }

    public async Task<(bool Ok, string Msg)> _04Delete(int? id, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();
        var st = await StatusOf(cn, tx, id, schema);
        if (st == null) return (false, "Adjustment not found.");
        if (st != "New") return (false, "Only a New adjustment can be deleted.");
        await ReleaseReserved(cn, tx, id, schema);
        await cn.ExecuteAsync($"delete from {schema}.InvAdjustmentDtl where AdjustmentHdrId = @Id", new { Id = id }, tx);
        await cn.ExecuteAsync($"delete from {schema}.InvAdjustmentHdr where Id = @Id", new { Id = id }, tx);
        tx.Commit();
        return (true, "Adjustment deleted.");
    }

    private static string MyApproverIds(string? schema, string? pisSchema) => $@"select a.Id from {schema}.InvApprover a
                         join {pisSchema}.empmas e on trim(e.EmpNumber) = trim(a.EmpNumber)
                         where a.Active = 1 and e.SystemId = @UserId";

    public async Task<(bool Ok, string Msg)> _05Submit(int? id, string? schema, string? pisSchema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();
        var st = await StatusOf(cn, tx, id, schema);
        if (st == null) return (false, "Adjustment not found.");
        if (st != "New" && st != "Rejected") return (false, "Only a New or Rejected adjustment can be submitted.");
        var lines = await cn.ExecuteScalarAsync<int>($"select count(*) from {schema}.InvAdjustmentDtl where AdjustmentHdrId = @Id", new { Id = id }, tx);
        if (lines == 0) return (false, "Add at least one item before submitting.");
        var h = (await cn.QueryAsync<InvadjustmenthdrModel>($"select ApproverId, CreatedBy from {schema}.InvAdjustmentHdr where Id = @Id", new { Id = id }, tx)).FirstOrDefault();
        if ((h?.ApproverId ?? 0) == 0) return (false, "Select the approver before submitting.");
        var ok = await cn.ExecuteScalarAsync<int>($@"select count(*) from {schema}.InvApprover a where a.Id = @Ap and a.Active = 1 and a.Id not in ({MyApproverIds(schema, pisSchema)})",
            new { Ap = h!.ApproverId, UserId = h.CreatedBy }, tx);
        if (ok == 0) return (false, "The selected approver is not available. Choose another approver.");
        await cn.ExecuteAsync($"update {schema}.InvAdjustmentHdr set Status = 'For Approval', SubmittedDate = @Now, RejectReason = '' where Id = @Id", new { Id = id, Now = DateTime.Now }, tx);
        tx.Commit();
        return (true, "Adjustment submitted for approval.");
    }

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

    public async Task<bool> _09IsApprover(int? userId, string? schema, string? pisSchema, string? conn)
    {
        var r = await _sql.FetchData<int, dynamic>($"select count(*) from ({MyApproverIds(schema, pisSchema)}) m", new { UserId = userId }, conn);
        return (r?.FirstOrDefault() ?? 0) > 0;
    }

    public async Task<List<InvadjustmenthdrModel>> _02ForApproval(int? userId, string? schema, string? pisSchema, string? conn)
    {
        if (!await _09IsApprover(userId, schema, pisSchema, conn)) return new List<InvadjustmenthdrModel>();
        var data = await _sql.FetchData<InvadjustmenthdrModel, dynamic>(Select(schema, pisSchema) +
            $" where h.Status = 'For Approval' and coalesce(h.CreatedBy, 0) <> @UserId and (coalesce(h.ApproverId, 0) = 0 or h.ApproverId in ({MyApproverIds(schema, pisSchema)})) order by h.Id", new { UserId = userId }, conn);
        return data ?? new List<InvadjustmenthdrModel>();
    }

    private static async Task<string?> Gate(System.Data.IDbConnection cn, System.Data.IDbTransaction tx, int? id, int? userId, string? schema, string? pisSchema)
    {
        var h = (await cn.QueryAsync<InvadjustmenthdrModel>($"select ApproverId, CreatedBy from {schema}.InvAdjustmentHdr where Id = @Id", new { Id = id }, tx)).FirstOrDefault();
        if (h == null) return "Adjustment not found.";
        if ((h.CreatedBy ?? 0) == (userId ?? -1)) return "You cannot approve or reject your own adjustment.";
        if ((h.ApproverId ?? 0) > 0)
        {
            var mine = await cn.ExecuteScalarAsync<int>($"select count(*) from ({MyApproverIds(schema, pisSchema)}) m where m.Id = @Ap", new { UserId = userId, Ap = h.ApproverId }, tx);
            if (mine == 0) return "This adjustment is assigned to another approver.";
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
        if (st == null) return (false, "Adjustment not found.");
        if (st != "For Approval") return (false, "Only an adjustment for approval can be approved.");
        var gate = await Gate(cn, tx, id, userId, schema, pisSchema);
        if (gate != null) return (false, gate);
        await cn.ExecuteAsync($"update {schema}.InvAdjustmentHdr set Status = 'Approved', ApprovedBy = @UserId, ApprovedDate = @Now where Id = @Id", new { Id = id, UserId = userId ?? 0, Now = DateTime.Now }, tx);
        tx.Commit();
        return (true, "Adjustment approved.");
    }

    public async Task<(bool Ok, string Msg)> _07Reject(int? id, int? userId, string? reason, string? schema, string? pisSchema, string? conn)
    {
        if (!await _09IsApprover(userId, schema, pisSchema, conn)) return (false, "You are not in the approver list.");
        if (string.IsNullOrWhiteSpace(reason)) return (false, "Enter the reason for rejection.");
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();
        var st = await StatusOf(cn, tx, id, schema);
        if (st == null) return (false, "Adjustment not found.");
        if (st != "For Approval") return (false, "Only an adjustment for approval can be rejected.");
        var gate = await Gate(cn, tx, id, userId, schema, pisSchema);
        if (gate != null) return (false, gate);
        await cn.ExecuteAsync($"update {schema}.InvAdjustmentHdr set Status = 'Rejected', ApprovedBy = @UserId, ApprovedDate = @Now, RejectReason = @Reason where Id = @Id", new { Id = id, UserId = userId ?? 0, Now = DateTime.Now, Reason = reason!.Trim() }, tx);
        tx.Commit();
        return (true, "Adjustment rejected.");
    }

    public async Task<(bool Ok, string Msg)> _08Cancel(int? id, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();
        var st = await StatusOf(cn, tx, id, schema);
        if (st == null) return (false, "Adjustment not found.");
        if (st == "Posted") return (false, "A posted adjustment cannot be cancelled. Void it instead.");
        if (st == "Cancelled" || st == "Void") return (false, $"This adjustment is already {st.ToLower()}.");
        await ReleaseReserved(cn, tx, id, schema);
        await cn.ExecuteAsync($"update {schema}.InvAdjustmentHdr set Status = 'Cancelled' where Id = @Id", new { Id = id }, tx);
        tx.Commit();
        return (true, "Adjustment cancelled.");
    }

    public async Task<(bool Ok, string Msg)> _10Post(int? id, int? userId, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();
        var st = await StatusOf(cn, tx, id, schema);
        if (st == null) return (false, "Adjustment not found.");
        if (st != "Approved") return (false, "Only an approved adjustment can be posted.");

        var neg = await cn.ExecuteScalarAsync<int>($@"select count(*) from {schema}.InvItems i
                                 join (select InvItemId, sum(Qty) q from {schema}.InvAdjustmentDtl where AdjustmentHdrId = @Id group by InvItemId) d on d.InvItemId = i.Id
                                 where coalesce(i.stock, 0) + d.q < 0", new { Id = id }, tx);
        if (neg > 0) return (false, "Cannot post: stock would become negative.");

        await cn.ExecuteAsync($@"update {schema}.InvReceivingDtl r join {schema}.InvAdjustmentDtl d on d.ReceivingDtlId = r.Id and d.AdjustmentHdrId = @Id and d.Qty < 0
                                 set r.QtyReserved = greatest(coalesce(r.QtyReserved, 0) + d.Qty, 0), r.QtyIssued = coalesce(r.QtyIssued, 0) - d.Qty", new { Id = id }, tx);

        var incs = (await cn.QueryAsync<InvadjustmentdtlModel>($"select * from {schema}.InvAdjustmentDtl where AdjustmentHdrId = @Id and Qty > 0", new { Id = id }, tx)).ToList();
        foreach (var d in incs)
        {
            await cn.ExecuteAsync($@"insert into {schema}.InvReceivingDtl (ReceivingHdrId, InvItemId, qtyRcvd, QtyReserved, QtyIssued, LocationId, up, status, SerialNo, LicNo, TagNo)
                                     values (0, @I, @Q, 0, 0, 0, 0, 'Adj', '', '', '')", new { I = d.InvItemId, Q = d.Qty }, tx);
            var lot = await cn.ExecuteScalarAsync<int>("select last_insert_id()", transaction: tx);
            await cn.ExecuteAsync($"update {schema}.InvAdjustmentDtl set ReceivingDtlId = @Lot where Id = @Id", new { Lot = lot, Id = d.Id }, tx);
        }

        await cn.ExecuteAsync($@"update {schema}.InvItems i
                                 join (select InvItemId, sum(Qty) q from {schema}.InvAdjustmentDtl where AdjustmentHdrId = @Id group by InvItemId) d on d.InvItemId = i.Id
                                 set i.stock = coalesce(i.stock, 0) + d.q", new { Id = id }, tx);
        await cn.ExecuteAsync($"update {schema}.InvAdjustmentHdr set Status = 'Posted', PostedDate = @Now, PostedBy = @UserId where Id = @Id", new { Id = id, UserId = userId ?? 0, Now = DateTime.Now }, tx);
        tx.Commit();
        return (true, "Adjustment posted. Stock updated.");
    }

    public async Task<(bool Ok, string Msg)> _11Void(int? id, int? userId, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();
        var st = await StatusOf(cn, tx, id, schema);
        if (st == null) return (false, "Adjustment not found.");
        if (st != "Posted") return (false, "Only a posted adjustment can be voided.");

        var used = await cn.ExecuteScalarAsync<int>($@"select count(*) from {schema}.InvAdjustmentDtl d join {schema}.InvReceivingDtl r on r.Id = d.ReceivingDtlId
                                 where d.AdjustmentHdrId = @Id and d.Qty > 0 and (coalesce(r.QtyIssued, 0) > 0 or coalesce(r.QtyReserved, 0) > 0)", new { Id = id }, tx);
        if (used > 0) return (false, "Cannot void: items added by this adjustment were already issued or reserved.");

        var neg = await cn.ExecuteScalarAsync<int>($@"select count(*) from {schema}.InvItems i
                                 join (select InvItemId, sum(Qty) q from {schema}.InvAdjustmentDtl where AdjustmentHdrId = @Id group by InvItemId) d on d.InvItemId = i.Id
                                 where coalesce(i.stock, 0) - d.q < 0", new { Id = id }, tx);
        if (neg > 0) return (false, "Cannot void: stock would become negative.");

        await cn.ExecuteAsync($@"update {schema}.InvReceivingDtl r join {schema}.InvAdjustmentDtl d on d.ReceivingDtlId = r.Id and d.AdjustmentHdrId = @Id and d.Qty < 0
                                 set r.QtyIssued = greatest(coalesce(r.QtyIssued, 0) + d.Qty, 0)", new { Id = id }, tx);
        await cn.ExecuteAsync($@"delete r from {schema}.InvReceivingDtl r join {schema}.InvAdjustmentDtl d on d.ReceivingDtlId = r.Id and d.AdjustmentHdrId = @Id and d.Qty > 0", new { Id = id }, tx);
        await cn.ExecuteAsync($@"update {schema}.InvItems i
                                 join (select InvItemId, sum(Qty) q from {schema}.InvAdjustmentDtl where AdjustmentHdrId = @Id group by InvItemId) d on d.InvItemId = i.Id
                                 set i.stock = coalesce(i.stock, 0) - d.q", new { Id = id }, tx);
        await cn.ExecuteAsync($"update {schema}.InvAdjustmentHdr set Status = 'Void', VoidDate = @Now, VoidBy = @UserId where Id = @Id", new { Id = id, UserId = userId ?? 0, Now = DateTime.Now }, tx);
        tx.Commit();
        return (true, "Adjustment voided. Stock reversed.");
    }
}

public interface IInvadjustmentDataAccess
{
    Task<InvadjustmenthdrModel?> _01(InvadjustmenthdrModel m, string? schema, string? conn);
    Task<List<InvadjustmenthdrModel>> _02(string? schema, string? pisSchema, string? conn);
    Task _03(int? id, InvadjustmenthdrModel m, string? schema, string? conn);
    Task<(bool Ok, string Msg)> _04Delete(int? id, string? schema, string? conn);
    Task<List<InvadjustmentdtlModel>> _02Lines(int? hdrId, string? schema, string? conn);
    Task<decimal> _02Stock(int? itemId, string? schema, string? conn);
    Task<(bool Ok, string Msg)> _01AddLine(int? hdrId, int? itemId, decimal qty, string? schema, string? conn);
    Task<(bool Ok, string Msg)> _04RemoveItem(int? hdrId, int? itemId, string? schema, string? conn);
    Task<(bool Ok, string Msg)> _05Submit(int? id, string? schema, string? pisSchema, string? conn);
    Task<List<InvapproverModel>> _02Selectable(int? userId, string? schema, string? pisSchema, string? conn);
    Task<List<InvadjustmenthdrModel>> _02ForApproval(int? userId, string? schema, string? pisSchema, string? conn);
    Task<(bool Ok, string Msg)> _06Approve(int? id, int? userId, string? schema, string? pisSchema, string? conn);
    Task<(bool Ok, string Msg)> _07Reject(int? id, int? userId, string? reason, string? schema, string? pisSchema, string? conn);
    Task<(bool Ok, string Msg)> _08Cancel(int? id, string? schema, string? conn);
    Task<bool> _09IsApprover(int? userId, string? schema, string? pisSchema, string? conn);
    Task<(bool Ok, string Msg)> _10Post(int? id, int? userId, string? schema, string? conn);
    Task<(bool Ok, string Msg)> _11Void(int? id, int? userId, string? schema, string? conn);
}
