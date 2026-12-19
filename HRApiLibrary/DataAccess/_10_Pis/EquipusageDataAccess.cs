using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class EquipusageDataAccess : IEquipusageDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public EquipusageDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<EquipusageModel?> _01(EquipusageModel equip, string? schema, string? conn)
    {
        string? sql = $@"insert into {schema}.EquipUsage (Code, Name) values (trim(@Code), trim(@Name))";
        await _sql.ExecuteCmd<dynamic>(sql, equip, conn);

        sql = $@"select * from {schema}.EquipUsage where Id = (select @@IDENTITY)";
        var res = await _sql.FetchData<EquipusageModel?, dynamic>(sql, new { }, conn);
        return res?.FirstOrDefault();
    }

    public async Task<List<EquipusageModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipUsage order by Name";
        var data = await _sql.FetchData<EquipusageModel, dynamic>(sql, new { }, conn);
        return data ?? new List<EquipusageModel>();
    }

    public async Task<EquipusageModel?> _02ById(int? id, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipUsage where Id = @Id";
        var data = await _sql.FetchData<EquipusageModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<List<EquipusageModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipUsage
                         where trim(upper(Code)) = trim(upper(@Code)) or trim(upper(Name)) = trim(upper(@Name))";
        var data = await _sql.FetchData<EquipusageModel, dynamic>(sql, new { Code = code, Name = name }, conn);
        return data ?? new List<EquipusageModel>();
    }

    public async Task<EquipusageModel?> _03(int? id, EquipusageModel equip, string? schema, string? conn)
    {
        string? sql = $@"update {schema}.EquipUsage set Code = trim(@Code), Name = trim(@Name) where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id, equip.Code, equip.Name }, conn);
        return await _02ById(id, schema, conn);
    }

    public async Task<EquipusageModel?> _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"delete from {schema}.EquipUsage where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);
        return await _02ById(id, schema, conn);
    }
}

public interface IEquipusageDataAccess
{
    Task<EquipusageModel?> _01(EquipusageModel equip, string? schema, string? conn);
    Task<List<EquipusageModel>> _02(string? schema, string? conn);
    Task<EquipusageModel?> _02ById(int? id, string? schema, string? conn);
    Task<List<EquipusageModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn);
    Task<EquipusageModel?> _03(int? id, EquipusageModel equip, string? schema, string? conn);
    Task<EquipusageModel?> _04(int? id, string? schema, string? conn);
}
