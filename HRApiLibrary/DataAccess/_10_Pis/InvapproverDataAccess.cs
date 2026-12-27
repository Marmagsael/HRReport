using Dapper;
using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class InvapproverDataAccess : IInvapproverDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public InvapproverDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<List<InvapproverModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select a.Id, trim(a.EmpNumber) EmpNumber, a.Active, a.UserId, a.LogDate,
                                trim(concat_ws(' ', trim(e.EMPLASTNM), trim(e.EMPFIRSTNM))) EmpName
                         from {schema}.InvApprover a left join {schema}.empmas e on e.EMPNUMBER = a.EmpNumber order by e.EMPLASTNM, e.EMPFIRSTNM";
        var data = await _sql.FetchData<InvapproverModel, dynamic>(sql, new { }, conn);
        return data ?? new List<InvapproverModel>();
    }

    public async Task<(bool Ok, string Msg)> _01(string? empNumber, int? userId, string? schema, string? conn)
    {
        if (string.IsNullOrWhiteSpace(empNumber)) return (false, "Select an employee.");
        var dup = await _sql.FetchData<int, dynamic>($"select count(*) from {schema}.InvApprover where trim(EmpNumber) = trim(@E)", new { E = empNumber }, conn);
        if ((dup?.FirstOrDefault() ?? 0) > 0) return (false, "This employee is already an approver.");
        await _sql.ExecuteCmd<dynamic>($"insert into {schema}.InvApprover (EmpNumber, Active, UserId, LogDate) values (trim(@E), 1, @U, @Now)", new { E = empNumber, U = userId ?? 0, Now = DateTime.Now }, conn);
        return (true, "Approver added.");
    }

    public async Task _03Active(int? id, bool active, string? schema, string? conn)
        => await _sql.ExecuteCmd<dynamic>($"update {schema}.InvApprover set Active = @A where Id = @Id", new { Id = id, A = active ? 1 : 0 }, conn);

    public async Task _04Delete(int? id, string? schema, string? conn)
        => await _sql.ExecuteCmd<dynamic>($"delete from {schema}.InvApprover where Id = @Id", new { Id = id }, conn);
}

public interface IInvapproverDataAccess
{
    Task<List<InvapproverModel>> _02(string? schema, string? conn);
    Task<(bool Ok, string Msg)> _01(string? empNumber, int? userId, string? schema, string? conn);
    Task _03Active(int? id, bool active, string? schema, string? conn);
    Task _04Delete(int? id, string? schema, string? conn);
}
