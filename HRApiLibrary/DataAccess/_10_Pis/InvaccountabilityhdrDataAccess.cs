using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class InvaccountabilityhdrDataAccess : IInvaccountabilityhdrDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public InvaccountabilityhdrDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<InvaccountabilityhdrModel?> _01(InvaccountabilityhdrModel m, string? schema, string? conn)
    {
        string? sql = $@"insert into {schema}.InvAccountabilityHdr (DocNo, DocDate, TransType, DivId, DeptId, SecId, ClNumber, EmpNumber, LocationId, FromEmpNumber, FromClNumber, IssuedBy, ApprovedBy, Remarks, status, CreatedBy) values (@DocNo, @DocDate, @TransType, @DivId, @DeptId, @SecId, @ClNumber, @EmpNumber, @LocationId, @FromEmpNumber, @FromClNumber, @IssuedBy, @ApprovedBy, @Remarks, @status, @CreatedBy)";
        await _sql.ExecuteCmd<dynamic>(sql, m, conn);

        sql = $@"select * from {schema}.InvAccountabilityHdr where Id = (select @@IDENTITY)";
        var res = await _sql.FetchData<InvaccountabilityhdrModel?, dynamic>(sql, new { }, conn);
        return res?.FirstOrDefault();
    }

    public async Task<List<InvaccountabilityhdrModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select * from {schema}.InvAccountabilityHdr order by Id";
        var data = await _sql.FetchData<InvaccountabilityhdrModel, dynamic>(sql, new { }, conn);
        return data ?? new List<InvaccountabilityhdrModel>();
    }

    public async Task<InvaccountabilityhdrModel?> _02ById(int? id, string? schema, string? conn)
    {
        string? sql = $@"select * from {schema}.InvAccountabilityHdr where Id = @Id";
        var data = await _sql.FetchData<InvaccountabilityhdrModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<InvaccountabilityhdrModel?> _03(int? id, InvaccountabilityhdrModel m, string? schema, string? conn)
    {
        m.Id = id;
        string? sql = $@"update {schema}.InvAccountabilityHdr set DocNo = @DocNo, DocDate = @DocDate, TransType = @TransType, DivId = @DivId, DeptId = @DeptId, SecId = @SecId, ClNumber = @ClNumber, EmpNumber = @EmpNumber, LocationId = @LocationId, FromEmpNumber = @FromEmpNumber, FromClNumber = @FromClNumber, IssuedBy = @IssuedBy, ApprovedBy = @ApprovedBy, Remarks = @Remarks, status = @status, CreatedBy = @CreatedBy where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, m, conn);
        return await _02ById(id, schema, conn);
    }

    public async Task _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"delete from {schema}.InvAccountabilityHdr where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);
    }
}

public interface IInvaccountabilityhdrDataAccess
{
    Task<InvaccountabilityhdrModel?> _01(InvaccountabilityhdrModel m, string? schema, string? conn);
    Task<List<InvaccountabilityhdrModel>> _02(string? schema, string? conn);
    Task<InvaccountabilityhdrModel?> _02ById(int? id, string? schema, string? conn);
    Task<InvaccountabilityhdrModel?> _03(int? id, InvaccountabilityhdrModel m, string? schema, string? conn);
    Task _04(int? id, string? schema, string? conn);
}
