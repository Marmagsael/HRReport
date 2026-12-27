using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class InvusageDataAccess : IInvusageDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public InvusageDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<InvusageModel?> _01(InvusageModel equip, string? schema, string? conn)
    {
        string? sql = $@"insert into {schema}.InvUsage (Code, Name) values (trim(@Code), trim(@Name))";
        await _sql.ExecuteCmd<dynamic>(sql, equip, conn);

        sql = $@"select * from {schema}.InvUsage where Id = (select @@IDENTITY)";
        var res = await _sql.FetchData<InvusageModel?, dynamic>(sql, new { }, conn);
        return res?.FirstOrDefault();
    }

    public async Task<List<InvusageModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.InvUsage order by Name";
        var data = await _sql.FetchData<InvusageModel, dynamic>(sql, new { }, conn);
        return data ?? new List<InvusageModel>();
    }

    public async Task<InvusageModel?> _02ById(int? id, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.InvUsage where Id = @Id";
        var data = await _sql.FetchData<InvusageModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<List<InvusageModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.InvUsage
                         where trim(upper(Code)) = trim(upper(@Code)) or trim(upper(Name)) = trim(upper(@Name))";
        var data = await _sql.FetchData<InvusageModel, dynamic>(sql, new { Code = code, Name = name }, conn);
        return data ?? new List<InvusageModel>();
    }

    public async Task<InvusageModel?> _03(int? id, InvusageModel equip, string? schema, string? conn)
    {
        string? sql = $@"update {schema}.InvUsage set Code = trim(@Code), Name = trim(@Name) where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id, equip.Code, equip.Name }, conn);
        return await _02ById(id, schema, conn);
    }

    public async Task<InvusageModel?> _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"delete from {schema}.InvUsage where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);
        return await _02ById(id, schema, conn);
    }
}

public interface IInvusageDataAccess
{
    Task<InvusageModel?> _01(InvusageModel equip, string? schema, string? conn);
    Task<List<InvusageModel>> _02(string? schema, string? conn);
    Task<InvusageModel?> _02ById(int? id, string? schema, string? conn);
    Task<List<InvusageModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn);
    Task<InvusageModel?> _03(int? id, InvusageModel equip, string? schema, string? conn);
    Task<InvusageModel?> _04(int? id, string? schema, string? conn);
}
