using Dapper;
using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class InvrequestdtlDataAccess : IInvrequestdtlDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public InvrequestdtlDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<List<InvrequestdtlModel>> _02ByParent(int? hdrId, string? schema, string? conn, bool? accountable = null)
    {
        string? sql = $@"select d.*, i.itemname ItemName, i.uom ItemUom,
                                coalesce((select sum(x.Qty) from {schema}.InvIssuanceDtl x join {schema}.InvIssuanceHdr y on y.Id = x.IssuanceHdrId
                                          where x.RequestDtlId = d.Id and y.Status = 'New'), 0) QtyPending,
                                d.Qty - coalesce(d.QtyIssued, 0) -
                                coalesce((select sum(x.Qty) from {schema}.InvIssuanceDtl x join {schema}.InvIssuanceHdr y on y.Id = x.IssuanceHdrId
                                          where x.RequestDtlId = d.Id and y.Status = 'New'), 0) Outstanding
                         from {schema}.InvRequestDtl d
                         left join {schema}.InvItems i on i.Id = d.InvItemId
                         where d.RequestHdrId = @Id {(accountable.HasValue ? "and " + InvKinds.ItemFilter(schema, "i", accountable.Value) : "")} order by d.Id";
        var data = await _sql.FetchData<InvrequestdtlModel, dynamic>(sql, new { Id = hdrId }, conn);
        return data ?? new List<InvrequestdtlModel>();
    }

    public async Task<(bool Ok, string Msg)> _01Add(int? hdrId, int? itemId, decimal qty, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();
        var st = (await cn.QueryAsync<string?>($"select Status from {schema}.InvRequestHdr where Id = @Id for update", new { Id = hdrId }, tx)).FirstOrDefault()?.Trim();
        if (st == null) return (false, "Request not found.");
        if (st != "New" && st != "Rejected") return (false, "Items can only be changed on a New or Rejected request.");

        var existing = (await cn.QueryAsync<int?>($"select Id from {schema}.InvRequestDtl where RequestHdrId = @H and InvItemId = @I limit 1", new { H = hdrId, I = itemId }, tx)).FirstOrDefault();
        if (existing != null)
            await cn.ExecuteAsync($"update {schema}.InvRequestDtl set Qty = Qty + @Q where Id = @Id", new { Q = qty, Id = existing }, tx);
        else
            await cn.ExecuteAsync($"insert into {schema}.InvRequestDtl (RequestHdrId, InvItemId, Qty, QtyIssued) values (@H, @I, @Q, 0)", new { H = hdrId, I = itemId, Q = qty }, tx);
        tx.Commit();
        return (true, "Item added.");
    }

    public async Task<(bool Ok, string Msg)> _03Qty(int? id, decimal qty, string? schema, string? conn)
    {
        if (qty <= 0) return (false, "Quantity must be greater than zero.");
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();
        var hdr = (await cn.QueryAsync<int?>($"select RequestHdrId from {schema}.InvRequestDtl where Id = @Id", new { Id = id }, tx)).FirstOrDefault();
        if (hdr == null) return (false, "Item not found.");
        var st = (await cn.QueryAsync<string?>($"select Status from {schema}.InvRequestHdr where Id = @Id for update", new { Id = hdr }, tx)).FirstOrDefault()?.Trim();
        if (st != "New" && st != "Rejected") return (false, "Items can only be changed on a New or Rejected request.");
        await cn.ExecuteAsync($"update {schema}.InvRequestDtl set Qty = @Q where Id = @Id", new { Q = qty, Id = id }, tx);
        tx.Commit();
        return (true, "Item updated.");
    }

    public async Task<(bool Ok, string Msg)> _04Remove(int? id, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();
        var hdr = (await cn.QueryAsync<int?>($"select RequestHdrId from {schema}.InvRequestDtl where Id = @Id", new { Id = id }, tx)).FirstOrDefault();
        if (hdr == null) return (false, "Item not found.");
        var st = (await cn.QueryAsync<string?>($"select Status from {schema}.InvRequestHdr where Id = @Id for update", new { Id = hdr }, tx)).FirstOrDefault()?.Trim();
        if (st != "New" && st != "Rejected") return (false, "Items can only be changed on a New or Rejected request.");
        await cn.ExecuteAsync($"delete from {schema}.InvRequestDtl where Id = @Id", new { Id = id }, tx);
        tx.Commit();
        return (true, "Item removed.");
    }
}

public interface IInvrequestdtlDataAccess
{
    Task<List<InvrequestdtlModel>> _02ByParent(int? hdrId, string? schema, string? conn, bool? accountable = null);
    Task<(bool Ok, string Msg)> _01Add(int? hdrId, int? itemId, decimal qty, string? schema, string? conn);
    Task<(bool Ok, string Msg)> _03Qty(int? id, decimal qty, string? schema, string? conn);
    Task<(bool Ok, string Msg)> _04Remove(int? id, string? schema, string? conn);
}
