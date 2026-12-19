using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class InvcategoryDataAccess : IInvcategoryDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public InvcategoryDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<InvcategoryModel?> _01(InvcategoryModel equip, string? schema, string? conn)
    {
        string? sql = $@"insert into {schema}.InvCategory (Code, Name) values (trim(@Code), trim(@Name))";
        await _sql.ExecuteCmd<dynamic>(sql, equip, conn);

        sql = $@"select * from {schema}.InvCategory where Id = (select @@IDENTITY)";
        var res = await _sql.FetchData<InvcategoryModel?, dynamic>(sql, new { }, conn);
        return res?.FirstOrDefault();
    }

    public async Task<List<InvcategoryModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.InvCategory order by Name";
        var data = await _sql.FetchData<InvcategoryModel, dynamic>(sql, new { }, conn);
        return data ?? new List<InvcategoryModel>();
    }

    public async Task<InvcategoryModel?> _02ById(int? id, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.InvCategory where Id = @Id";
        var data = await _sql.FetchData<InvcategoryModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<List<InvcategoryModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.InvCategory
                         where trim(upper(Code)) = trim(upper(@Code)) or trim(upper(Name)) = trim(upper(@Name))";
        var data = await _sql.FetchData<InvcategoryModel, dynamic>(sql, new { Code = code, Name = name }, conn);
        return data ?? new List<InvcategoryModel>();
    }

    public async Task<InvcategoryModel?> _03(int? id, InvcategoryModel equip, string? schema, string? conn)
    {
        string? sql = $@"update {schema}.InvCategory set Code = trim(@Code), Name = trim(@Name) where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id, equip.Code, equip.Name }, conn);
        return await _02ById(id, schema, conn);
    }

    public async Task<InvcategoryModel?> _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"delete from {schema}.InvCategory where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);
        return await _02ById(id, schema, conn);
    }
}

public interface IInvcategoryDataAccess
{
    Task<InvcategoryModel?> _01(InvcategoryModel equip, string? schema, string? conn);
    Task<List<InvcategoryModel>> _02(string? schema, string? conn);
    Task<InvcategoryModel?> _02ById(int? id, string? schema, string? conn);
    Task<List<InvcategoryModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn);
    Task<InvcategoryModel?> _03(int? id, InvcategoryModel equip, string? schema, string? conn);
    Task<InvcategoryModel?> _04(int? id, string? schema, string? conn);
}
