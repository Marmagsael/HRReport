using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class InvmakeDataAccess : IInvmakeDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public InvmakeDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<InvmakeModel?> _01(InvmakeModel equip, string? schema, string? conn)
    {
        string? sql = $@"insert into {schema}.InvMake (Code, Name) values (trim(@Code), trim(@Name))";
        await _sql.ExecuteCmd<dynamic>(sql, equip, conn);

        sql = $@"select * from {schema}.InvMake where Id = (select @@IDENTITY)";
        var res = await _sql.FetchData<InvmakeModel?, dynamic>(sql, new { }, conn);
        return res?.FirstOrDefault();
    }

    public async Task<List<InvmakeModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.InvMake order by Name";
        var data = await _sql.FetchData<InvmakeModel, dynamic>(sql, new { }, conn);
        return data ?? new List<InvmakeModel>();
    }

    public async Task<InvmakeModel?> _02ById(int? id, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.InvMake where Id = @Id";
        var data = await _sql.FetchData<InvmakeModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<List<InvmakeModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.InvMake
                         where trim(upper(Code)) = trim(upper(@Code)) or trim(upper(Name)) = trim(upper(@Name))";
        var data = await _sql.FetchData<InvmakeModel, dynamic>(sql, new { Code = code, Name = name }, conn);
        return data ?? new List<InvmakeModel>();
    }

    public async Task<InvmakeModel?> _03(int? id, InvmakeModel equip, string? schema, string? conn)
    {
        string? sql = $@"update {schema}.InvMake set Code = trim(@Code), Name = trim(@Name) where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id, equip.Code, equip.Name }, conn);
        return await _02ById(id, schema, conn);
    }

    public async Task<InvmakeModel?> _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"delete from {schema}.InvMake where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);
        return await _02ById(id, schema, conn);
    }
}

public interface IInvmakeDataAccess
{
    Task<InvmakeModel?> _01(InvmakeModel equip, string? schema, string? conn);
    Task<List<InvmakeModel>> _02(string? schema, string? conn);
    Task<InvmakeModel?> _02ById(int? id, string? schema, string? conn);
    Task<List<InvmakeModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn);
    Task<InvmakeModel?> _03(int? id, InvmakeModel equip, string? schema, string? conn);
    Task<InvmakeModel?> _04(int? id, string? schema, string? conn);
}
