using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class InvlookupDataAccess : IInvlookupDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public InvlookupDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<List<InvlookupModel>> _02Clients(string? term, int take, string? schema, string? conn)
    {
        string? sql = $@"select trim(CLNUMBER) Code, trim(CLNAME) Name from {schema}.client
                         where @Term = '' or CLNUMBER like concat('%', @Term, '%') or CLNAME like concat('%', @Term, '%')
                         order by CLNAME limit {take}";
        var data = await _sql.FetchData<InvlookupModel, dynamic>(sql, new { Term = term?.Trim() ?? "" }, conn);
        return data ?? new List<InvlookupModel>();
    }

    public async Task<InvlookupModel?> _02ClientByCode(string? code, string? schema, string? conn)
    {
        string? sql = $"select trim(CLNUMBER) Code, trim(CLNAME) Name from {schema}.client where trim(CLNUMBER) = trim(@Code) limit 1";
        var data = await _sql.FetchData<InvlookupModel, dynamic>(sql, new { Code = code }, conn);
        return data?.FirstOrDefault();
    }

    private const string EmpName = "trim(concat_ws(' ', trim(EMPLASTNM), trim(EMPFIRSTNM)))";

    public async Task<List<InvlookupModel>> _02Employees(string? term, int take, string? schema, string? conn)
    {
        string? sql = $@"select trim(EMPNUMBER) Code, {EmpName} Name from {schema}.empmas
                         where @Term = '' or EMPNUMBER like concat('%', @Term, '%') or EMPLASTNM like concat('%', @Term, '%') or EMPFIRSTNM like concat('%', @Term, '%')
                         order by EMPLASTNM, EMPFIRSTNM limit {take}";
        var data = await _sql.FetchData<InvlookupModel, dynamic>(sql, new { Term = term?.Trim() ?? "" }, conn);
        return data ?? new List<InvlookupModel>();
    }

    public async Task<InvlookupModel?> _02EmployeeByUserId(int? userId, string? schema, string? pisSchema, string? conn)
    {
        string? sql = $@"select trim(o.EMPNUMBER) Code, trim(concat_ws(' ', trim(o.EMPLASTNM), trim(o.EMPFIRSTNM))) Name from {pisSchema}.empmas p
                         join {schema}.empmas o on trim(o.EMPNUMBER) = trim(p.EmpNumber) where p.SystemId = @UserId limit 1";
        var data = await _sql.FetchData<InvlookupModel, dynamic>(sql, new { UserId = userId }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<InvlookupModel?> _02EmployeeByNumber(string? number, string? schema, string? conn)
    {
        string? sql = $"select trim(EMPNUMBER) Code, {EmpName} Name from {schema}.empmas where trim(EMPNUMBER) = trim(@Num) limit 1";
        var data = await _sql.FetchData<InvlookupModel, dynamic>(sql, new { Num = number }, conn);
        return data?.FirstOrDefault();
    }
}

public interface IInvlookupDataAccess
{
    Task<InvlookupModel?> _02EmployeeByUserId(int? userId, string? schema, string? pisSchema, string? conn);
    Task<List<InvlookupModel>> _02Clients(string? term, int take, string? schema, string? conn);
    Task<InvlookupModel?> _02ClientByCode(string? code, string? schema, string? conn);
    Task<List<InvlookupModel>> _02Employees(string? term, int take, string? schema, string? conn);
    Task<InvlookupModel?> _02EmployeeByNumber(string? number, string? schema, string? conn);
}
