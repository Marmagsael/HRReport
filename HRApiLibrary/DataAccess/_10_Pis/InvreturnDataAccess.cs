using Dapper;
using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class InvreturnDataAccess : IInvreturnDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public InvreturnDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<List<InvreturnModel>> _02ByHdr(int? hdrId, string? schema, string? conn)
    {
        string? sql = $@"select r.*, d.InvItemId, d.SerialNo, d.TagNo, u.LoginName ByName
                         from {schema}.InvReturn r
                         join {schema}.InvIssuanceDtl d on d.Id = r.IssuanceDtlId
                         left join main.users u on u.Id = r.UserId
                         where d.IssuanceHdrId = @Id order by r.Id desc";
        var data = await _sql.FetchData<InvreturnModel, dynamic>(sql, new { Id = hdrId }, conn);
        return data ?? new List<InvreturnModel>();
    }

    public async Task<(bool Ok, string Msg)> _01Return(int? dtlId, decimal qty, DateTime? date, string? condition, string? remarks, int? userId, string? schema, string? conn)
    {
        if (qty <= 0) return (false, "Quantity must be greater than zero.");
        if (date == null) return (false, "Return date is required.");

        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();

        var line = (await cn.QueryAsync<InvissuancedtlModel>($"select * from {schema}.InvIssuanceDtl where Id = @Id for update", new { Id = dtlId }, tx)).FirstOrDefault();
        if (line == null) return (false, "Item not found.");

        var hdr = (await cn.QueryAsync<InvissuancehdrModel>($"select Status, DocType from {schema}.InvIssuanceHdr where Id = @Id for update", new { Id = line.IssuanceHdrId }, tx)).FirstOrDefault();
        if (hdr == null || InvKinds.Norm(hdr.DocType) != InvKinds.Accountability) return (false, "Only accountability items can be returned.");
        if (hdr.Status?.Trim() != "Posted") return (false, "Only items of a Posted accountability can be returned.");

        var left = (line.Qty ?? 0) - (line.QtyReturned ?? 0);
        if (qty > left) return (false, $"Only {left:N2} left to return.");

        await cn.ExecuteAsync($@"insert into {schema}.InvReturn (IssuanceDtlId, DocDate, Qty, ItemCondition, Remarks, Status, UserId, LogDate)
                                 values (@Dtl, @Date, @Qty, @Cond, @Rem, 'Active', @User, @Now)",
            new { Dtl = dtlId, Date = date, Qty = qty, Cond = condition?.Trim() ?? "Good", Rem = remarks?.Trim() ?? "", User = userId ?? 0, Now = DateTime.Now }, tx);
        await Apply(cn, tx, line, qty, schema);

        tx.Commit();
        return (true, "Item returned. Stock updated.");
    }

    public async Task<(bool Ok, string Msg)> _07Void(int? id, string? schema, string? conn)
    {
        using var cn = _sql.GetConnString(conn);
        cn.Open();
        using var tx = cn.BeginTransaction();

        var ret = (await cn.QueryAsync<InvreturnModel>($"select * from {schema}.InvReturn where Id = @Id for update", new { Id = id }, tx)).FirstOrDefault();
        if (ret == null) return (false, "Return not found.");
        if (ret.Status?.Trim() == "Void") return (false, "This return is already void.");

        var line = (await cn.QueryAsync<InvissuancedtlModel>($"select * from {schema}.InvIssuanceDtl where Id = @Id for update", new { Id = ret.IssuanceDtlId }, tx)).FirstOrDefault();
        if (line == null) return (false, "Item not found.");

        var hdrStatus = (await cn.QueryAsync<string?>($"select Status from {schema}.InvIssuanceHdr where Id = @Id for update", new { Id = line.IssuanceHdrId }, tx)).FirstOrDefault()?.Trim();
        if (hdrStatus != "Posted") return (false, "The accountability is not posted.");

        var avail = await cn.ExecuteScalarAsync<decimal>($@"select coalesce(qtyRcvd, 0) - coalesce(QtyIssued, 0) - coalesce(QtyReserved, 0) from {schema}.InvReceivingDtl where Id = @Id for update", new { Id = line.ReceivingDtlId }, tx);
        if (avail < (ret.Qty ?? 0)) return (false, "The returned quantity was already issued to someone else.");

        var stockOk = await cn.ExecuteScalarAsync<int>($"select count(*) from {schema}.InvItems where Id = @Id and MonitorInv = 1 and coalesce(stock, 0) < @Q", new { Id = line.InvItemId, Q = ret.Qty ?? 0 }, tx);
        if (stockOk > 0) return (false, "Not enough stock to void this return.");

        await Apply(cn, tx, line, -(ret.Qty ?? 0), schema);
        await cn.ExecuteAsync($"update {schema}.InvReturn set Status = 'Void' where Id = @Id", new { Id = id }, tx);

        tx.Commit();
        return (true, "Return voided. Stock updated.");
    }

    private static async Task Apply(System.Data.IDbConnection cn, System.Data.IDbTransaction tx, InvissuancedtlModel line, decimal qty, string? schema)
    {
        await cn.ExecuteAsync($"update {schema}.InvIssuanceDtl set QtyReturned = greatest(coalesce(QtyReturned, 0) + @Q, 0) where Id = @Id", new { Q = qty, Id = line.Id }, tx);
        await cn.ExecuteAsync($"update {schema}.InvReceivingDtl set QtyIssued = greatest(coalesce(QtyIssued, 0) - @Q, 0) where Id = @Id", new { Q = qty, Id = line.ReceivingDtlId }, tx);
        await cn.ExecuteAsync($"update {schema}.InvItems set stock = coalesce(stock, 0) + @Q where Id = @Id and MonitorInv = 1", new { Q = qty, Id = line.InvItemId }, tx);
    }
}

public interface IInvreturnDataAccess
{
    Task<List<InvreturnModel>> _02ByHdr(int? hdrId, string? schema, string? conn);
    Task<(bool Ok, string Msg)> _01Return(int? dtlId, decimal qty, DateTime? date, string? condition, string? remarks, int? userId, string? schema, string? conn);
    Task<(bool Ok, string Msg)> _07Void(int? id, string? schema, string? conn);
}
