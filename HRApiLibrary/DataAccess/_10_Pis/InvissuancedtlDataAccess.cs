using Dapper;
using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class InvissuancedtlDataAccess : IInvissuancedtlDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public InvissuancedtlDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<List<InvissuancedtlModel>> _02ByParent(int? hdrId, string? schema, string? conn)
    {
        string? sql = $@"select d.*, h.TransNo RcvTransNo from {schema}.InvIssuanceDtl d
                         left join {schema}.InvReceivingDtl r on r.Id = d.ReceivingDtlId
                         left join {schema}.InvReceivingHdr h on h.Id = r.ReceivingHdrId
                         where d.IssuanceHdrId = @Id order by d.Id";
        var data = await _sql.FetchData<InvissuancedtlModel, dynamic>(sql, new { Id = hdrId }, conn);
        return data ?? new List<InvissuancedtlModel>();
    }

    public async Task<List<InvissuancelotModel>> _02Lots(int? itemId, string? schema, string? conn)
    {
        string? sql = $@"select d.Id, h.TransNo RcvTransNo, h.DocDate, d.SerialNo, d.TagNo, d.up,
                                (coalesce(d.qtyRcvd, 0) - coalesce(d.QtyIssued, 0) - coalesce(d.QtyReserved, 0)) Available
                         from {schema}.InvReceivingDtl d
                         left join {schema}.InvReceivingHdr h on h.Id = d.ReceivingHdrId
                         where d.InvItemId = @Item and (d.ReceivingHdrId = 0 or h.Status = 'Posted')
                           and (coalesce(d.qtyRcvd, 0) - coalesce(d.QtyIssued, 0) - coalesce(d.QtyReserved, 0)) > 0
                         order by coalesce(h.DocDate, '1900-01-01'), d.ReceivingHdrId, d.Id";
        var data = await _sql.FetchData<InvissuancelotModel, dynamic>(sql, new { Item = itemId }, conn);
        return data ?? new List<InvissuancelotModel>();
    }

    public async Task<(bool Ok, string Msg)> _01Add(int? hdrId, int? requestDtlId, decimal qty, int? lotId, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();

        var head = (await cn.QueryAsync<InvissuancehdrModel>($"select Status, DocType from {schema}.InvIssuanceHdr where Id = @Id for update", new { Id = hdrId }, tx)).FirstOrDefault();
        var status = head?.Status?.Trim();
        if (status == null) return (false, "Issuance not found.");
        if (status != "New") return (false, "Items can only be added to a New issuance.");
        var accountable = InvKinds.Norm(head!.DocType) == InvKinds.Accountability;

        var rq = (await cn.QueryAsync<InvrequestdtlModel>($@"select d.Id, d.InvItemId, d.Qty,
                                d.Qty - coalesce(d.QtyIssued, 0) - coalesce((select sum(x.Qty) from {schema}.InvIssuanceDtl x join {schema}.InvIssuanceHdr y on y.Id = x.IssuanceHdrId
                                          where x.RequestDtlId = d.Id and y.Status = 'New'), 0) Outstanding
                         from {schema}.InvRequestDtl d join {schema}.InvIssuanceHdr h on h.RequestHdrId = d.RequestHdrId
                         where d.Id = @Id and h.Id = @Hdr", new { Id = requestDtlId, Hdr = hdrId }, tx)).FirstOrDefault();
        if (rq == null) return (false, "Item is not part of the request.");
        if (qty > (rq.Outstanding ?? 0)) return (false, $"Only {rq.Outstanding:N2} still outstanding on the request.");
        var itemId = rq.InvItemId;
        var okKind = await cn.ExecuteScalarAsync<int>($"select count(*) from {schema}.InvItems i where i.Id = @Id and {InvKinds.ItemFilter(schema, "i", accountable)}", new { Id = itemId }, tx);
        if (okKind == 0) return (false, accountable ? "This item is expendable. Use Issuance instead." : "This item is semi-expendable or non-expendable. Use Accountability instead.");

        var lots = (await cn.QueryAsync<InvissuancelotModel>($@"select d.Id, h.TransNo RcvTransNo, h.DocDate, d.SerialNo, d.TagNo, d.up,
                                (coalesce(d.qtyRcvd, 0) - coalesce(d.QtyIssued, 0) - coalesce(d.QtyReserved, 0)) Available
                         from {schema}.InvReceivingDtl d
                         left join {schema}.InvReceivingHdr h on h.Id = d.ReceivingHdrId
                         where d.InvItemId = @Item and (d.ReceivingHdrId = 0 or h.Status = 'Posted') {(lotId.HasValue ? "and d.Id = @Lot" : "")}
                         order by coalesce(h.DocDate, '1900-01-01'), d.ReceivingHdrId, d.Id for update", new { Item = itemId, Lot = lotId }, tx))
                   .Where(x => (x.Available ?? 0) > 0).ToList();

        var remaining = qty;
        foreach (var lot in lots)
        {
            if (remaining <= 0) break;
            var take = Math.Min(remaining, lot.Available ?? 0);
            await cn.ExecuteAsync($@"insert into {schema}.InvIssuanceDtl (IssuanceHdrId, InvItemId, ReceivingDtlId, RequestDtlId, Qty, up, SerialNo, TagNo)
                                     values (@Hdr, @Item, @Lot, @Rq, @Qty, @Up, @Sn, @Tag)",
                new { Hdr = hdrId, Item = itemId, Lot = lot.Id, Rq = requestDtlId, Qty = take, Up = lot.up ?? 0, Sn = lot.SerialNo?.Trim() ?? "", Tag = lot.TagNo?.Trim() ?? "" }, tx);
            await cn.ExecuteAsync($"update {schema}.InvReceivingDtl set QtyReserved = coalesce(QtyReserved, 0) + @Q where Id = @Lot", new { Q = take, Lot = lot.Id }, tx);
            remaining -= take;
        }

        if (remaining > 0)
        {
            var got = qty - remaining;
            return (false, lotId.HasValue ? $"Only {got:N2} available in the selected lot." : $"Only {got:N2} available for this item.");
        }

        tx.Commit();
        return (true, "Item added.");
    }

    public async Task<(bool Ok, string Msg)> _04Remove(int? id, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();

        var line = (await cn.QueryAsync<InvissuancedtlModel>($"select * from {schema}.InvIssuanceDtl where Id = @Id for update", new { Id = id }, tx)).FirstOrDefault();
        if (line == null) return (false, "Item not found.");

        var status = (await cn.QueryAsync<string?>($"select Status from {schema}.InvIssuanceHdr where Id = @Id for update", new { Id = line.IssuanceHdrId }, tx)).FirstOrDefault()?.Trim();
        if (status != "New") return (false, "Items can only be removed from a New issuance.");

        await cn.ExecuteAsync($"update {schema}.InvReceivingDtl set QtyReserved = greatest(coalesce(QtyReserved, 0) - @Q, 0) where Id = @Lot", new { Q = line.Qty ?? 0, Lot = line.ReceivingDtlId }, tx);
        await cn.ExecuteAsync($"delete from {schema}.InvIssuanceDtl where Id = @Id", new { Id = id }, tx);

        tx.Commit();
        return (true, "Item removed.");
    }
}

public interface IInvissuancedtlDataAccess
{
    Task<List<InvissuancedtlModel>> _02ByParent(int? hdrId, string? schema, string? conn);
    Task<List<InvissuancelotModel>> _02Lots(int? itemId, string? schema, string? conn);
    Task<(bool Ok, string Msg)> _01Add(int? hdrId, int? requestDtlId, decimal qty, int? lotId, string? schema, string? conn);
    Task<(bool Ok, string Msg)> _04Remove(int? id, string? schema, string? conn);
}
