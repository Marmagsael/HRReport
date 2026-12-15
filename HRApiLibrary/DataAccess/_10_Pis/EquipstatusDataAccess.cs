using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class EquipstatusDataAccess : IEquipstatusDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public EquipstatusDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<EquipstatusModel?> _01(EquipstatusModel equip, string? schema, string? conn)
    {
        string? sql = $@"insert into {schema}.EquipStatus (Code, Name) values (trim(@Code), trim(@Name))";
        await _sql.ExecuteCmd<dynamic>(sql, equip, conn);

        sql = $@"select * from {schema}.EquipStatus where Id = (select @@IDENTITY)";
        var res = await _sql.FetchData<EquipstatusModel?, dynamic>(sql, new { }, conn);
        return res?.FirstOrDefault();
    }

    public async Task<List<EquipstatusModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipStatus order by Name";
        var data = await _sql.FetchData<EquipstatusModel, dynamic>(sql, new { }, conn);
        return data ?? new List<EquipstatusModel>();
    }

    public async Task<EquipstatusModel?> _02ById(int? id, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipStatus where Id = @Id";
        var data = await _sql.FetchData<EquipstatusModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<List<EquipstatusModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipStatus
                         where trim(upper(Code)) = trim(upper(@Code)) or trim(upper(Name)) = trim(upper(@Name))";
        var data = await _sql.FetchData<EquipstatusModel, dynamic>(sql, new { Code = code, Name = name }, conn);
        return data ?? new List<EquipstatusModel>();
    }

    public async Task<EquipstatusModel?> _03(int? id, EquipstatusModel equip, string? schema, string? conn)
    {
        string? sql = $@"update {schema}.EquipStatus set Code = trim(@Code), Name = trim(@Name) where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id, equip.Code, equip.Name }, conn);
        return await _02ById(id, schema, conn);
    }

    public async Task<EquipstatusModel?> _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"delete from {schema}.EquipStatus where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);
        return await _02ById(id, schema, conn);
    }
}

public interface IEquipstatusDataAccess
{
    Task<EquipstatusModel?> _01(EquipstatusModel equip, string? schema, string? conn);
    Task<List<EquipstatusModel>> _02(string? schema, string? conn);
    Task<EquipstatusModel?> _02ById(int? id, string? schema, string? conn);
    Task<List<EquipstatusModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn);
    Task<EquipstatusModel?> _03(int? id, EquipstatusModel equip, string? schema, string? conn);
    Task<EquipstatusModel?> _04(int? id, string? schema, string? conn);
}
