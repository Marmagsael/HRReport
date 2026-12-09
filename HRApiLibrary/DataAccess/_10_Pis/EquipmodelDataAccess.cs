using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class EquipmodelDataAccess : IEquipmodelDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public EquipmodelDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<EquipmodelModel?> _01(EquipmodelModel equip, string? schema, string? conn)
    {
        string? sql = $@"insert into {schema}.EquipModel (Code, Name) values (trim(@Code), trim(@Name))";
        await _sql.ExecuteCmd<dynamic>(sql, equip, conn);

        sql = $@"select * from {schema}.EquipModel where Id = (select @@IDENTITY)";
        var res = await _sql.FetchData<EquipmodelModel?, dynamic>(sql, new { }, conn);
        return res?.FirstOrDefault();
    }

    public async Task<List<EquipmodelModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipModel order by Name";
        var data = await _sql.FetchData<EquipmodelModel, dynamic>(sql, new { }, conn);
        return data ?? new List<EquipmodelModel>();
    }

    public async Task<EquipmodelModel?> _02ById(int? id, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipModel where Id = @Id";
        var data = await _sql.FetchData<EquipmodelModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<List<EquipmodelModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipModel
                         where trim(upper(Code)) = trim(upper(@Code)) or trim(upper(Name)) = trim(upper(@Name))";
        var data = await _sql.FetchData<EquipmodelModel, dynamic>(sql, new { Code = code, Name = name }, conn);
        return data ?? new List<EquipmodelModel>();
    }

    public async Task<EquipmodelModel?> _03(int? id, EquipmodelModel equip, string? schema, string? conn)
    {
        string? sql = $@"update {schema}.EquipModel set Code = trim(@Code), Name = trim(@Name) where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id, equip.Code, equip.Name }, conn);
        return await _02ById(id, schema, conn);
    }

    public async Task<EquipmodelModel?> _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"delete from {schema}.EquipModel where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);
        return await _02ById(id, schema, conn);
    }
}

public interface IEquipmodelDataAccess
{
    Task<EquipmodelModel?> _01(EquipmodelModel equip, string? schema, string? conn);
    Task<List<EquipmodelModel>> _02(string? schema, string? conn);
    Task<EquipmodelModel?> _02ById(int? id, string? schema, string? conn);
    Task<List<EquipmodelModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn);
    Task<EquipmodelModel?> _03(int? id, EquipmodelModel equip, string? schema, string? conn);
    Task<EquipmodelModel?> _04(int? id, string? schema, string? conn);
}
