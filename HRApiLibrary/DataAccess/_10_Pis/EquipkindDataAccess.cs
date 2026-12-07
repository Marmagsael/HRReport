using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class EquipkindDataAccess : IEquipkindDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public EquipkindDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<EquipkindModel?> _01(EquipkindModel equip, string? schema, string? conn)
    {
        string? sql = $@"insert into {schema}.EquipKind (Code, Name) values (trim(@Code), trim(@Name))";
        await _sql.ExecuteCmd<dynamic>(sql, equip, conn);

        sql = $@"select * from {schema}.EquipKind where Id = (select @@IDENTITY)";
        var res = await _sql.FetchData<EquipkindModel?, dynamic>(sql, new { }, conn);
        return res?.FirstOrDefault();
    }

    public async Task<List<EquipkindModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipKind order by Name";
        var data = await _sql.FetchData<EquipkindModel, dynamic>(sql, new { }, conn);
        return data ?? new List<EquipkindModel>();
    }

    public async Task<EquipkindModel?> _02ById(int? id, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipKind where Id = @Id";
        var data = await _sql.FetchData<EquipkindModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<List<EquipkindModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipKind
                         where trim(upper(Code)) = trim(upper(@Code)) or trim(upper(Name)) = trim(upper(@Name))";
        var data = await _sql.FetchData<EquipkindModel, dynamic>(sql, new { Code = code, Name = name }, conn);
        return data ?? new List<EquipkindModel>();
    }

    public async Task<EquipkindModel?> _03(int? id, EquipkindModel equip, string? schema, string? conn)
    {
        string? sql = $@"update {schema}.EquipKind set Code = trim(@Code), Name = trim(@Name) where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id, equip.Code, equip.Name }, conn);
        return await _02ById(id, schema, conn);
    }

    public async Task<EquipkindModel?> _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"delete from {schema}.EquipKind where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);
        return await _02ById(id, schema, conn);
    }
}

public interface IEquipkindDataAccess
{
    Task<EquipkindModel?> _01(EquipkindModel equip, string? schema, string? conn);
    Task<List<EquipkindModel>> _02(string? schema, string? conn);
    Task<EquipkindModel?> _02ById(int? id, string? schema, string? conn);
    Task<List<EquipkindModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn);
    Task<EquipkindModel?> _03(int? id, EquipkindModel equip, string? schema, string? conn);
    Task<EquipkindModel?> _04(int? id, string? schema, string? conn);
}
