using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class InvtypeDataAccess : IInvtypeDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public InvtypeDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<InvtypeModel?> _01(InvtypeModel equip, string? schema, string? conn)
    {
        string? sql = $@"insert into {schema}.InvType (Code, Name) values (trim(@Code), trim(@Name))";
        await _sql.ExecuteCmd<dynamic>(sql, equip, conn);

        sql = $@"select * from {schema}.InvType where Id = (select @@IDENTITY)";
        var res = await _sql.FetchData<InvtypeModel?, dynamic>(sql, new { }, conn);
        return res?.FirstOrDefault();
    }

    public async Task<List<InvtypeModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.InvType order by Name";
        var data = await _sql.FetchData<InvtypeModel, dynamic>(sql, new { }, conn);
        return data ?? new List<InvtypeModel>();
    }

    public async Task<InvtypeModel?> _02ById(int? id, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.InvType where Id = @Id";
        var data = await _sql.FetchData<InvtypeModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<List<InvtypeModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name from {schema}.InvType
                         where trim(upper(Code)) = trim(upper(@Code)) or trim(upper(Name)) = trim(upper(@Name))";
        var data = await _sql.FetchData<InvtypeModel, dynamic>(sql, new { Code = code, Name = name }, conn);
        return data ?? new List<InvtypeModel>();
    }

    public async Task<InvtypeModel?> _03(int? id, InvtypeModel equip, string? schema, string? conn)
    {
        string? sql = $@"update {schema}.InvType set Code = trim(@Code), Name = trim(@Name) where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id, equip.Code, equip.Name }, conn);
        return await _02ById(id, schema, conn);
    }

    public async Task<InvtypeModel?> _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"delete from {schema}.InvType where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);
        return await _02ById(id, schema, conn);
    }
}

public interface IInvtypeDataAccess
{
    Task<InvtypeModel?> _01(InvtypeModel equip, string? schema, string? conn);
    Task<List<InvtypeModel>> _02(string? schema, string? conn);
    Task<InvtypeModel?> _02ById(int? id, string? schema, string? conn);
    Task<List<InvtypeModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn);
    Task<InvtypeModel?> _03(int? id, InvtypeModel equip, string? schema, string? conn);
    Task<InvtypeModel?> _04(int? id, string? schema, string? conn);
}
