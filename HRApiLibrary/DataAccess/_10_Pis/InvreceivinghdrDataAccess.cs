using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;
using Dapper;

namespace HRApiLibrary.DataAccess._10_Pis;

public class InvreceivinghdrDataAccess : IInvreceivinghdrDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public InvreceivinghdrDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<InvreceivinghdrModel?> _01(InvreceivinghdrModel m, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();

        await cn.ExecuteAsync($@"insert into {schema}.InvReceivingHdr (TransNo, PoNo, InvSupplierId, DocDate, Status, DelvryType, PayTerms, DrNo, InvDateRcvd, RefNo, UserId, LogDate)
                                 select ifnull(max(TransNo), 0) + 1, @PoNo, @InvSupplierId, @DocDate, @Status, @DelvryType, @PayTerms, @DrNo, @InvDateRcvd, @RefNo, @UserId, @LogDate
                                 from {schema}.InvReceivingHdr", m);

        var id = await cn.ExecuteScalarAsync<int>("select last_insert_id()");
        var res = await cn.QueryAsync<InvreceivinghdrModel>($"select * from {schema}.InvReceivingHdr where Id = @Id", new { Id = id });
        return res.FirstOrDefault();
    }

    public async Task<List<InvreceivinghdrModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select h.Id, h.TransNo, h.PoNo, h.InvSupplierId, h.DocDate,
                                case when h.Status = 'Posted' and exists (select 1 from {schema}.InvReceivingDtl d where d.ReceivingHdrId = h.Id and (coalesce(d.QtyIssued, 0) > 0 or coalesce(d.QtyReserved, 0) > 0)) then 'Locked' else h.Status end Status,
                                h.DelvryType, h.PayTerms, h.DrNo, h.InvDateRcvd, h.RefNo, h.UserId, h.LogDate, h.PostedDate, h.PostedBy, h.VoidDate, h.VoidBy,
                                s.Name SupplierName, u.LoginName PostedByName, v.LoginName VoidByName,
                                (select count(*) from {schema}.InvReceivingDtl x where x.ReceivingHdrId = h.Id) LineCount,
                                (select coalesce(sum(x.qtyRcvd * x.up), 0) from {schema}.InvReceivingDtl x where x.ReceivingHdrId = h.Id) TotalAmount
                         from {schema}.InvReceivingHdr h
                         left join {schema}.InvSupplier s on s.Id = h.InvSupplierId
                         left join main.users u on u.Id = h.PostedBy
                         left join main.users v on v.Id = h.VoidBy
                         order by h.Id";
        var data = await _sql.FetchData<InvreceivinghdrModel, dynamic>(sql, new { }, conn);
        return data ?? new List<InvreceivinghdrModel>();
    }

    public async Task<int?> _02DuplicateDr(int? supplierId, string? drNo, int? excludeId, string? schema, string? conn)
    {
        if (supplierId == null || string.IsNullOrWhiteSpace(drNo)) return null;
        string? sql = $@"select TransNo from {schema}.InvReceivingHdr where InvSupplierId = @SupplierId and trim(DrNo) = @DrNo and Id <> @ExcludeId and coalesce(Status, '') <> 'Void' order by Id limit 1";
        var data = await _sql.FetchData<int?, dynamic>(sql, new { SupplierId = supplierId, DrNo = drNo.Trim(), ExcludeId = excludeId ?? 0 }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<InvreceivinghdrModel?> _02ById(int? id, string? schema, string? conn)
    {
        string? sql = $@"select * from {schema}.InvReceivingHdr where Id = @Id";
        var data = await _sql.FetchData<InvreceivinghdrModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<(bool Ok, string Msg)> _05Post(int? id, int? userId, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();

        var status = (await cn.QueryAsync<string?>($"select Status from {schema}.InvReceivingHdr where Id = @Id for update", new { Id = id }, tx)).FirstOrDefault()?.Trim();
        if (status == null) return (false, "Receiving not found.");
        if (status == "Posted") return (false, "This receiving is already posted.");

        var lines = await cn.ExecuteScalarAsync<int>($"select count(*) from {schema}.InvReceivingDtl where ReceivingHdrId = @Id", new { Id = id }, tx);
        if (lines == 0) return (false, "Add at least one item before posting.");

        await cn.ExecuteAsync($@"update {schema}.InvItems i
                                 join (select InvItemId, sum(qtyRcvd) q from {schema}.InvReceivingDtl where ReceivingHdrId = @Id group by InvItemId) d on d.InvItemId = i.Id
                                 set i.stock = coalesce(i.stock, 0) + d.q
                                 where i.MonitorInv = 1", new { Id = id }, tx);
        await cn.ExecuteAsync($"update {schema}.InvReceivingHdr set Status = 'Posted', PostedDate = @Now, PostedBy = @UserId where Id = @Id", new { Id = id, UserId = userId ?? 0, Now = DateTime.Now }, tx);

        tx.Commit();
        return (true, "Receiving posted. Stock updated.");
    }

    public async Task<(bool Ok, string Msg)> _06Unpost(int? id, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();

        var status = (await cn.QueryAsync<string?>($"select Status from {schema}.InvReceivingHdr where Id = @Id for update", new { Id = id }, tx)).FirstOrDefault()?.Trim();
        if (status == null) return (false, "Receiving not found.");
        if (status != "Posted") return (false, "This receiving is not posted.");

        var issued = await cn.ExecuteScalarAsync<int>($"select count(*) from {schema}.InvReceivingDtl where ReceivingHdrId = @Id and (coalesce(QtyIssued, 0) > 0 or coalesce(QtyReserved, 0) > 0)", new { Id = id }, tx);
        if (issued > 0) return (false, "Cannot unpost: items from this receiving were already issued or reserved.");

        var short_ = await cn.ExecuteScalarAsync<int>($@"select count(*) from {schema}.InvItems i
                                 join (select InvItemId, sum(qtyRcvd) q from {schema}.InvReceivingDtl where ReceivingHdrId = @Id group by InvItemId) d on d.InvItemId = i.Id
                                 where i.MonitorInv = 1 and coalesce(i.stock, 0) < d.q", new { Id = id }, tx);
        if (short_ > 0) return (false, "Cannot unpost: stock would become negative.");

        await cn.ExecuteAsync($@"update {schema}.InvItems i
                                 join (select InvItemId, sum(qtyRcvd) q from {schema}.InvReceivingDtl where ReceivingHdrId = @Id group by InvItemId) d on d.InvItemId = i.Id
                                 set i.stock = coalesce(i.stock, 0) - d.q
                                 where i.MonitorInv = 1", new { Id = id }, tx);
        await cn.ExecuteAsync($"update {schema}.InvReceivingHdr set Status = 'New', PostedDate = null, PostedBy = 0 where Id = @Id", new { Id = id }, tx);

        tx.Commit();
        return (true, "Receiving unposted. Stock reversed.");
    }

    public async Task<(bool Ok, string Msg)> _07Void(int? id, int? userId, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();

        var status = (await cn.QueryAsync<string?>($"select Status from {schema}.InvReceivingHdr where Id = @Id for update", new { Id = id }, tx)).FirstOrDefault()?.Trim();
        if (status == null) return (false, "Receiving not found.");
        if (status == "Void") return (false, "This receiving is already void.");

        if (status == "Posted")
        {
            var issued = await cn.ExecuteScalarAsync<int>($"select count(*) from {schema}.InvReceivingDtl where ReceivingHdrId = @Id and (coalesce(QtyIssued, 0) > 0 or coalesce(QtyReserved, 0) > 0)", new { Id = id }, tx);
            if (issued > 0) return (false, "Cannot void: items from this receiving were already issued or reserved.");

            var short_ = await cn.ExecuteScalarAsync<int>($@"select count(*) from {schema}.InvItems i
                                 join (select InvItemId, sum(qtyRcvd) q from {schema}.InvReceivingDtl where ReceivingHdrId = @Id group by InvItemId) d on d.InvItemId = i.Id
                                 where i.MonitorInv = 1 and coalesce(i.stock, 0) < d.q", new { Id = id }, tx);
            if (short_ > 0) return (false, "Cannot void: stock would become negative.");

            await cn.ExecuteAsync($@"update {schema}.InvItems i
                                 join (select InvItemId, sum(qtyRcvd) q from {schema}.InvReceivingDtl where ReceivingHdrId = @Id group by InvItemId) d on d.InvItemId = i.Id
                                 set i.stock = coalesce(i.stock, 0) - d.q
                                 where i.MonitorInv = 1", new { Id = id }, tx);
        }

        await cn.ExecuteAsync($"update {schema}.InvReceivingHdr set Status = 'Void', VoidDate = @Now, VoidBy = @UserId where Id = @Id", new { Id = id, UserId = userId ?? 0, Now = DateTime.Now }, tx);

        tx.Commit();
        return (true, status == "Posted" ? "Receiving voided. Stock reversed." : "Receiving voided.");
    }

    public async Task<InvreceivinghdrModel?> _03(int? id, InvreceivinghdrModel m, string? schema, string? conn)
    {
        m.Id = id;
        string? sql = $@"update {schema}.InvReceivingHdr set TransNo = @TransNo, PoNo = @PoNo, InvSupplierId = @InvSupplierId, DocDate = @DocDate, Status = @Status, DelvryType = @DelvryType, PayTerms = @PayTerms, DrNo = @DrNo, InvDateRcvd = @InvDateRcvd, RefNo = @RefNo, UserId = @UserId, LogDate = @LogDate where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, m, conn);
        return await _02ById(id, schema, conn);
    }

    public async Task _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"delete from {schema}.InvReceivingHdr where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);
    }
}

public interface IInvreceivinghdrDataAccess
{
    Task<InvreceivinghdrModel?> _01(InvreceivinghdrModel m, string? schema, string? conn);
    Task<List<InvreceivinghdrModel>> _02(string? schema, string? conn);
    Task<InvreceivinghdrModel?> _02ById(int? id, string? schema, string? conn);
    Task<int?> _02DuplicateDr(int? supplierId, string? drNo, int? excludeId, string? schema, string? conn);
    Task<(bool Ok, string Msg)> _05Post(int? id, int? userId, string? schema, string? conn);
    Task<(bool Ok, string Msg)> _06Unpost(int? id, string? schema, string? conn);
    Task<(bool Ok, string Msg)> _07Void(int? id, int? userId, string? schema, string? conn);
    Task<InvreceivinghdrModel?> _03(int? id, InvreceivinghdrModel m, string? schema, string? conn);
    Task _04(int? id, string? schema, string? conn);
}
