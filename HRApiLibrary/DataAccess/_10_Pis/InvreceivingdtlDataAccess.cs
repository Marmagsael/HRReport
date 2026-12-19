using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class InvreceivingdtlDataAccess : IInvreceivingdtlDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public InvreceivingdtlDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<InvreceivingdtlModel?> _01(InvreceivingdtlModel m, string? schema, string? conn)
    {
        string? sql = $@"insert into {schema}.InvReceivingDtl (ReceivingHdrId, InvItemId, qtyRcvd, QtyReserved, QtyIssued, Expiration, LocationId, up, status, SerialNo, LicNo, TagNo) values (@ReceivingHdrId, @InvItemId, @qtyRcvd, @QtyReserved, @QtyIssued, @Expiration, @LocationId, @up, @status, @SerialNo, @LicNo, @TagNo)";
        await _sql.ExecuteCmd<dynamic>(sql, m, conn);

        sql = $@"select * from {schema}.InvReceivingDtl where Id = (select @@IDENTITY)";
        var res = await _sql.FetchData<InvreceivingdtlModel?, dynamic>(sql, new { }, conn);
        return res?.FirstOrDefault();
    }

    public async Task<List<InvreceivingdtlModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select * from {schema}.InvReceivingDtl order by Id";
        var data = await _sql.FetchData<InvreceivingdtlModel, dynamic>(sql, new { }, conn);
        return data ?? new List<InvreceivingdtlModel>();
    }

    public async Task<InvreceivingdtlModel?> _02ById(int? id, string? schema, string? conn)
    {
        string? sql = $@"select * from {schema}.InvReceivingDtl where Id = @Id";
        var data = await _sql.FetchData<InvreceivingdtlModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<List<InvreceivingdtlModel>> _02ByParent(int? parentId, string? schema, string? conn)
    {
        string? sql = $@"select * from {schema}.InvReceivingDtl where ReceivingHdrId = @ParentId order by Id";
        var data = await _sql.FetchData<InvreceivingdtlModel, dynamic>(sql, new { ParentId = parentId }, conn);
        return data ?? new List<InvreceivingdtlModel>();
    }

    public async Task<InvreceivingdtlModel?> _03(int? id, InvreceivingdtlModel m, string? schema, string? conn)
    {
        m.Id = id;
        string? sql = $@"update {schema}.InvReceivingDtl set ReceivingHdrId = @ReceivingHdrId, InvItemId = @InvItemId, qtyRcvd = @qtyRcvd, QtyReserved = @QtyReserved, QtyIssued = @QtyIssued, Expiration = @Expiration, LocationId = @LocationId, up = @up, status = @status, SerialNo = @SerialNo, LicNo = @LicNo, TagNo = @TagNo where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, m, conn);
        return await _02ById(id, schema, conn);
    }

    public async Task _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"delete from {schema}.InvReceivingDtl where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);
    }
}

public interface IInvreceivingdtlDataAccess
{
    Task<InvreceivingdtlModel?> _01(InvreceivingdtlModel m, string? schema, string? conn);
    Task<List<InvreceivingdtlModel>> _02(string? schema, string? conn);
    Task<InvreceivingdtlModel?> _02ById(int? id, string? schema, string? conn);
    Task<List<InvreceivingdtlModel>> _02ByParent(int? parentId, string? schema, string? conn);
    Task<InvreceivingdtlModel?> _03(int? id, InvreceivingdtlModel m, string? schema, string? conn);
    Task _04(int? id, string? schema, string? conn);
}
