using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class EquiptagsDataAccess : IEquiptagsDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public EquiptagsDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<EquiptagsModel?> _01(EquiptagsModel equip, string? schema, string? conn)
    {
        string? sql = $@"insert into {schema}.EquipTags (Code, Name) values (trim(@Code), trim(@Name))";
        await _sql.ExecuteCmd<dynamic>(sql, equip, conn);

        sql = $@"select * from {schema}.EquipTags where Id = (select @@IDENTITY)";
        var res = await _sql.FetchData<EquiptagsModel?, dynamic>(sql, new { }, conn);
        return res?.FirstOrDefault();
    }

    public async Task<List<EquiptagsModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipTags order by Name";
        var data = await _sql.FetchData<EquiptagsModel, dynamic>(sql, new { }, conn);
        return data ?? new List<EquiptagsModel>();
    }

    public async Task<EquiptagsModel?> _02ById(int? id, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipTags where Id = @Id";
        var data = await _sql.FetchData<EquiptagsModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<List<EquiptagsModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipTags
                         where trim(upper(Code)) = trim(upper(@Code)) or trim(upper(Name)) = trim(upper(@Name))";
        var data = await _sql.FetchData<EquiptagsModel, dynamic>(sql, new { Code = code, Name = name }, conn);
        return data ?? new List<EquiptagsModel>();
    }

    public async Task<EquiptagsModel?> _03(int? id, EquiptagsModel equip, string? schema, string? conn)
    {
        string? sql = $@"update {schema}.EquipTags set Code = trim(@Code), Name = trim(@Name) where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id, equip.Code, equip.Name }, conn);
        return await _02ById(id, schema, conn);
    }

    public async Task<EquiptagsModel?> _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"delete from {schema}.EquipTags where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);
        return await _02ById(id, schema, conn);
    }
}

public interface IEquiptagsDataAccess
{
    Task<EquiptagsModel?> _01(EquiptagsModel equip, string? schema, string? conn);
    Task<List<EquiptagsModel>> _02(string? schema, string? conn);
    Task<EquiptagsModel?> _02ById(int? id, string? schema, string? conn);
    Task<List<EquiptagsModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn);
    Task<EquiptagsModel?> _03(int? id, EquiptagsModel equip, string? schema, string? conn);
    Task<EquiptagsModel?> _04(int? id, string? schema, string? conn);
}
