using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class EquipcategoryDataAccess : IEquipcategoryDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public EquipcategoryDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<EquipcategoryModel?> _01(EquipcategoryModel equip, string? schema, string? conn)
    {
        string? sql = $@"insert into {schema}.EquipCategory (Code, Name) values (trim(@Code), trim(@Name))";
        await _sql.ExecuteCmd<dynamic>(sql, equip, conn);

        sql = $@"select * from {schema}.EquipCategory where Id = (select @@IDENTITY)";
        var res = await _sql.FetchData<EquipcategoryModel?, dynamic>(sql, new { }, conn);
        return res?.FirstOrDefault();
    }

    public async Task<List<EquipcategoryModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipCategory order by Name";
        var data = await _sql.FetchData<EquipcategoryModel, dynamic>(sql, new { }, conn);
        return data ?? new List<EquipcategoryModel>();
    }

    public async Task<EquipcategoryModel?> _02ById(int? id, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipCategory where Id = @Id";
        var data = await _sql.FetchData<EquipcategoryModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<List<EquipcategoryModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipCategory
                         where trim(upper(Code)) = trim(upper(@Code)) or trim(upper(Name)) = trim(upper(@Name))";
        var data = await _sql.FetchData<EquipcategoryModel, dynamic>(sql, new { Code = code, Name = name }, conn);
        return data ?? new List<EquipcategoryModel>();
    }

    public async Task<EquipcategoryModel?> _03(int? id, EquipcategoryModel equip, string? schema, string? conn)
    {
        string? sql = $@"update {schema}.EquipCategory set Code = trim(@Code), Name = trim(@Name) where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id, equip.Code, equip.Name }, conn);
        return await _02ById(id, schema, conn);
    }

    public async Task<EquipcategoryModel?> _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"delete from {schema}.EquipCategory where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);
        return await _02ById(id, schema, conn);
    }
}

public interface IEquipcategoryDataAccess
{
    Task<EquipcategoryModel?> _01(EquipcategoryModel equip, string? schema, string? conn);
    Task<List<EquipcategoryModel>> _02(string? schema, string? conn);
    Task<EquipcategoryModel?> _02ById(int? id, string? schema, string? conn);
    Task<List<EquipcategoryModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn);
    Task<EquipcategoryModel?> _03(int? id, EquipcategoryModel equip, string? schema, string? conn);
    Task<EquipcategoryModel?> _04(int? id, string? schema, string? conn);
}
