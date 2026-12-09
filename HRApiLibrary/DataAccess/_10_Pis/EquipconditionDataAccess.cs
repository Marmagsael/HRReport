using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class EquipconditionDataAccess : IEquipconditionDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public EquipconditionDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<EquipconditionModel?> _01(EquipconditionModel equip, string? schema, string? conn)
    {
        string? sql = $@"insert into {schema}.EquipCondition (Code, Name) values (trim(@Code), trim(@Name))";
        await _sql.ExecuteCmd<dynamic>(sql, equip, conn);

        sql = $@"select * from {schema}.EquipCondition where Id = (select @@IDENTITY)";
        var res = await _sql.FetchData<EquipconditionModel?, dynamic>(sql, new { }, conn);
        return res?.FirstOrDefault();
    }

    public async Task<List<EquipconditionModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipCondition order by Name";
        var data = await _sql.FetchData<EquipconditionModel, dynamic>(sql, new { }, conn);
        return data ?? new List<EquipconditionModel>();
    }

    public async Task<EquipconditionModel?> _02ById(int? id, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipCondition where Id = @Id";
        var data = await _sql.FetchData<EquipconditionModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<List<EquipconditionModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipCondition
                         where trim(upper(Code)) = trim(upper(@Code)) or trim(upper(Name)) = trim(upper(@Name))";
        var data = await _sql.FetchData<EquipconditionModel, dynamic>(sql, new { Code = code, Name = name }, conn);
        return data ?? new List<EquipconditionModel>();
    }

    public async Task<EquipconditionModel?> _03(int? id, EquipconditionModel equip, string? schema, string? conn)
    {
        string? sql = $@"update {schema}.EquipCondition set Code = trim(@Code), Name = trim(@Name) where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id, equip.Code, equip.Name }, conn);
        return await _02ById(id, schema, conn);
    }

    public async Task<EquipconditionModel?> _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"delete from {schema}.EquipCondition where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);
        return await _02ById(id, schema, conn);
    }
}

public interface IEquipconditionDataAccess
{
    Task<EquipconditionModel?> _01(EquipconditionModel equip, string? schema, string? conn);
    Task<List<EquipconditionModel>> _02(string? schema, string? conn);
    Task<EquipconditionModel?> _02ById(int? id, string? schema, string? conn);
    Task<List<EquipconditionModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn);
    Task<EquipconditionModel?> _03(int? id, EquipconditionModel equip, string? schema, string? conn);
    Task<EquipconditionModel?> _04(int? id, string? schema, string? conn);
}
