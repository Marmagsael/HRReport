using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class InvuomDataAccess : IInvuomDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public InvuomDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<InvuomModel?> _01(InvuomModel uom, string? schema, string? conn)
    {
        string? sql = $@"insert into {schema}.InvUom (CodeS, CodeM) values (trim(@CodeS), trim(@CodeM))";
        await _sql.ExecuteCmd<dynamic>(sql, uom, conn);
        return await _02ByCode(uom.CodeS, schema, conn);
    }

    public async Task<List<InvuomModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select trim(CodeS) CodeS, trim(CodeM) CodeM from {schema}.InvUom order by CodeS";
        var data = await _sql.FetchData<InvuomModel, dynamic>(sql, new { }, conn);
        return data ?? new List<InvuomModel>();
    }

    public async Task<InvuomModel?> _02ByCode(string? code, string? schema, string? conn)
    {
        string? sql = $@"select trim(CodeS) CodeS, trim(CodeM) CodeM from {schema}.InvUom where trim(upper(CodeS)) = trim(upper(@Code))";
        var data = await _sql.FetchData<InvuomModel?, dynamic>(sql, new { Code = code }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<InvuomModel?> _03(string? code, InvuomModel uom, string? schema, string? conn)
    {
        string? sql = $@"update {schema}.InvUom set CodeM = trim(@CodeM) where trim(upper(CodeS)) = trim(upper(@Code))";
        await _sql.ExecuteCmd<dynamic>(sql, new { Code = code, uom.CodeM }, conn);
        return await _02ByCode(code, schema, conn);
    }

    public async Task _04(string? code, string? schema, string? conn)
    {
        string? sql = $@"delete from {schema}.InvUom where trim(upper(CodeS)) = trim(upper(@Code))";
        await _sql.ExecuteCmd<dynamic>(sql, new { Code = code }, conn);
    }
}

public interface IInvuomDataAccess
{
    Task<InvuomModel?> _01(InvuomModel uom, string? schema, string? conn);
    Task<List<InvuomModel>> _02(string? schema, string? conn);
    Task<InvuomModel?> _02ByCode(string? code, string? schema, string? conn);
    Task<InvuomModel?> _03(string? code, InvuomModel uom, string? schema, string? conn);
    Task _04(string? code, string? schema, string? conn);
}
