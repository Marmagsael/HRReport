using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class EquiptypeDataAccess : IEquiptypeDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public EquiptypeDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<EquiptypeModel?> _01(EquiptypeModel equip, string? schema, string? conn)
    {
        string? sql = $@"insert into {schema}.EquipType (Code, Name) values (trim(@Code), trim(@Name))";
        await _sql.ExecuteCmd<dynamic>(sql, equip, conn);

        sql = $@"select * from {schema}.EquipType where Id = (select @@IDENTITY)";
        var res = await _sql.FetchData<EquiptypeModel?, dynamic>(sql, new { }, conn);
        return res?.FirstOrDefault();
    }

    public async Task<List<EquiptypeModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipType order by Name";
        var data = await _sql.FetchData<EquiptypeModel, dynamic>(sql, new { }, conn);
        return data ?? new List<EquiptypeModel>();
    }

    public async Task<EquiptypeModel?> _02ById(int? id, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipType where Id = @Id";
        var data = await _sql.FetchData<EquiptypeModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<List<EquiptypeModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipType
                         where trim(upper(Code)) = trim(upper(@Code)) or trim(upper(Name)) = trim(upper(@Name))";
        var data = await _sql.FetchData<EquiptypeModel, dynamic>(sql, new { Code = code, Name = name }, conn);
        return data ?? new List<EquiptypeModel>();
    }

    public async Task<EquiptypeModel?> _03(int? id, EquiptypeModel equip, string? schema, string? conn)
    {
        string? sql = $@"update {schema}.EquipType set Code = trim(@Code), Name = trim(@Name) where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id, equip.Code, equip.Name }, conn);
        return await _02ById(id, schema, conn);
    }

    public async Task<EquiptypeModel?> _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"delete from {schema}.EquipType where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);
        return await _02ById(id, schema, conn);
    }
}

public interface IEquiptypeDataAccess
{
    Task<EquiptypeModel?> _01(EquiptypeModel equip, string? schema, string? conn);
    Task<List<EquiptypeModel>> _02(string? schema, string? conn);
    Task<EquiptypeModel?> _02ById(int? id, string? schema, string? conn);
    Task<List<EquiptypeModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn);
    Task<EquiptypeModel?> _03(int? id, EquiptypeModel equip, string? schema, string? conn);
    Task<EquiptypeModel?> _04(int? id, string? schema, string? conn);
}
