using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class InvaccountabilitydtlDataAccess : IInvaccountabilitydtlDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public InvaccountabilitydtlDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<InvaccountabilitydtlModel?> _01(InvaccountabilitydtlModel m, string? schema, string? conn)
    {
        string? sql = $@"insert into {schema}.InvAccountabilityDtl (InvAccountabilityHdrId, ReceivingDtlId, InvItemId, TagNo, SerialNo, Qty, up, ItemCondition, PrevAccountabilityDtlId, IsCurrentHolder, Remarks) values (@InvAccountabilityHdrId, @ReceivingDtlId, @InvItemId, @TagNo, @SerialNo, @Qty, @up, @ItemCondition, @PrevAccountabilityDtlId, @IsCurrentHolder, @Remarks)";
        await _sql.ExecuteCmd<dynamic>(sql, m, conn);

        sql = $@"select * from {schema}.InvAccountabilityDtl where Id = (select @@IDENTITY)";
        var res = await _sql.FetchData<InvaccountabilitydtlModel?, dynamic>(sql, new { }, conn);
        return res?.FirstOrDefault();
    }

    public async Task<List<InvaccountabilitydtlModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select * from {schema}.InvAccountabilityDtl order by Id";
        var data = await _sql.FetchData<InvaccountabilitydtlModel, dynamic>(sql, new { }, conn);
        return data ?? new List<InvaccountabilitydtlModel>();
    }

    public async Task<InvaccountabilitydtlModel?> _02ById(int? id, string? schema, string? conn)
    {
        string? sql = $@"select * from {schema}.InvAccountabilityDtl where Id = @Id";
        var data = await _sql.FetchData<InvaccountabilitydtlModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<List<InvaccountabilitydtlModel>> _02ByParent(int? parentId, string? schema, string? conn)
    {
        string? sql = $@"select * from {schema}.InvAccountabilityDtl where InvAccountabilityHdrId = @ParentId order by Id";
        var data = await _sql.FetchData<InvaccountabilitydtlModel, dynamic>(sql, new { ParentId = parentId }, conn);
        return data ?? new List<InvaccountabilitydtlModel>();
    }

    public async Task<InvaccountabilitydtlModel?> _03(int? id, InvaccountabilitydtlModel m, string? schema, string? conn)
    {
        m.Id = id;
        string? sql = $@"update {schema}.InvAccountabilityDtl set InvAccountabilityHdrId = @InvAccountabilityHdrId, ReceivingDtlId = @ReceivingDtlId, InvItemId = @InvItemId, TagNo = @TagNo, SerialNo = @SerialNo, Qty = @Qty, up = @up, ItemCondition = @ItemCondition, PrevAccountabilityDtlId = @PrevAccountabilityDtlId, IsCurrentHolder = @IsCurrentHolder, Remarks = @Remarks where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, m, conn);
        return await _02ById(id, schema, conn);
    }

    public async Task _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"delete from {schema}.InvAccountabilityDtl where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);
    }
}

public interface IInvaccountabilitydtlDataAccess
{
    Task<InvaccountabilitydtlModel?> _01(InvaccountabilitydtlModel m, string? schema, string? conn);
    Task<List<InvaccountabilitydtlModel>> _02(string? schema, string? conn);
    Task<InvaccountabilitydtlModel?> _02ById(int? id, string? schema, string? conn);
    Task<List<InvaccountabilitydtlModel>> _02ByParent(int? parentId, string? schema, string? conn);
    Task<InvaccountabilitydtlModel?> _03(int? id, InvaccountabilitydtlModel m, string? schema, string? conn);
    Task _04(int? id, string? schema, string? conn);
}
