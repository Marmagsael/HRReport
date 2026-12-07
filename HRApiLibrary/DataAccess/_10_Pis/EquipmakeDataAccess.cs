using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class EquipmakeDataAccess : IEquipmakeDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public EquipmakeDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<EquipmakeModel?> _01(EquipmakeModel equip, string? schema, string? conn)
    {
        string? sql = $@"insert into {schema}.EquipMake (Code, Name) values (trim(@Code), trim(@Name))";
        await _sql.ExecuteCmd<dynamic>(sql, equip, conn);

        sql = $@"select * from {schema}.EquipMake where Id = (select @@IDENTITY)";
        var res = await _sql.FetchData<EquipmakeModel?, dynamic>(sql, new { }, conn);
        return res?.FirstOrDefault();
    }

    public async Task<List<EquipmakeModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipMake order by Name";
        var data = await _sql.FetchData<EquipmakeModel, dynamic>(sql, new { }, conn);
        return data ?? new List<EquipmakeModel>();
    }

    public async Task<EquipmakeModel?> _02ById(int? id, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipMake where Id = @Id";
        var data = await _sql.FetchData<EquipmakeModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<List<EquipmakeModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.EquipMake
                         where trim(upper(Code)) = trim(upper(@Code)) or trim(upper(Name)) = trim(upper(@Name))";
        var data = await _sql.FetchData<EquipmakeModel, dynamic>(sql, new { Code = code, Name = name }, conn);
        return data ?? new List<EquipmakeModel>();
    }

    public async Task<EquipmakeModel?> _03(int? id, EquipmakeModel equip, string? schema, string? conn)
    {
        string? sql = $@"update {schema}.EquipMake set Code = trim(@Code), Name = trim(@Name) where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id, equip.Code, equip.Name }, conn);
        return await _02ById(id, schema, conn);
    }

    public async Task<EquipmakeModel?> _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"delete from {schema}.EquipMake where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);
        return await _02ById(id, schema, conn);
    }
}

public interface IEquipmakeDataAccess
{
    Task<EquipmakeModel?> _01(EquipmakeModel equip, string? schema, string? conn);
    Task<List<EquipmakeModel>> _02(string? schema, string? conn);
    Task<EquipmakeModel?> _02ById(int? id, string? schema, string? conn);
    Task<List<EquipmakeModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn);
    Task<EquipmakeModel?> _03(int? id, EquipmakeModel equip, string? schema, string? conn);
    Task<EquipmakeModel?> _04(int? id, string? schema, string? conn);
}
