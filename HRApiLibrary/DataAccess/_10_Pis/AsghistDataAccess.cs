using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class AsghistDataAccess : IAsghistDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public AsghistDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<List<AsghistEmployeeModel>> _02Search(string text, string? schema, string? conn)
    {
        string? sql = $@"select trim(e.EMPNUMBER) EmpNumber,
                                trim(concat_ws(', ', trim(e.EMPLASTNM), trim(concat_ws(' ', trim(e.EMPFIRSTNM), trim(e.EMPMIDNM))))) EmpName,
                                coalesce(trim(s.NAME), '') Status
                         from {schema}.empmas e left join {schema}.empstat s on s.CODE = e.EMPSTAT_
                         where e.EMPNUMBER like @Like or e.EMPLASTNM like @Like or e.EMPFIRSTNM like @Like
                         order by e.EMPLASTNM, e.EMPFIRSTNM
                         limit 200";
        var data = await _sql.FetchData<AsghistEmployeeModel, dynamic>(sql, new { Like = $"%{text.Trim()}%" }, conn);
        return data ?? new List<AsghistEmployeeModel>();
    }

    public async Task<AsghistEmployeeModel?> _02Employee(string empNumber, string? schema, string? conn)
    {
        string? sql = $@"select trim(e.EMPNUMBER) EmpNumber,
                                trim(concat_ws(', ', trim(e.EMPLASTNM), trim(concat_ws(' ', trim(e.EMPFIRSTNM), trim(e.EMPMIDNM))))) EmpName,
                                coalesce(trim(s.NAME), '') Status,
                                coalesce(trim(concat_ws(' - ', trim(c.CLNAME), trim(a.AREANAME))), '') ClName
                         from {schema}.empmas e
                         left join {schema}.empstat s on s.CODE = e.EMPSTAT_
                         left join {schema}.client c on c.CLNUMBER = e.CLIENT_
                         left join {schema}.area a on a.AREACODE = c.AREACODE
                         where e.EMPNUMBER = @EmpNumber";
        var data = await _sql.FetchData<AsghistEmployeeModel, dynamic>(sql, new { EmpNumber = empNumber }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<List<AsghistMoveModel>> _02Moves(string empNumber, string? schema, string? conn)
    {
        string? sql = $@"select trim(a.MODE) Mode, trim(a.NUMBER) Number, if(cast(a.PREPDATE as char) like '0000-00-00%', null, a.PREPDATE) PrepDate, trim(a.CLNUMBER) ClNumber,
                                coalesce(trim(concat_ws(' - ', trim(b.CLNAME), trim(d.AREANAME))), '') ClName,
                                if(cast(c.SADATE as char) like '0000-00-00%', null, c.SADATE) SaDate, coalesce(trim(c.REASON), '') Reason
                         from {schema}.movehdr a
                         left join {schema}.client b on b.CLNUMBER = a.CLNUMBER
                         left join {schema}.movedtl c on c.NUMBER = a.NUMBER and c.MODE = a.MODE
                         left join {schema}.area d on d.AREACODE = b.AREACODE
                         where c.EMPNUMBER = @EmpNumber and a.MODE in ('A', 'R', 'T')
                         order by a.PREPDATE";
        var data = await _sql.FetchData<AsghistMoveModel, dynamic>(sql, new { EmpNumber = empNumber }, conn);
        return data ?? new List<AsghistMoveModel>();
    }

    public async Task<List<AsghistLeaveModel>> _02Leaves(string empNumber, string? schema, string? conn)
    {
        string? sql = $@"select trim(a.LVNUMBER) ControlNo, if(cast(a.LVDATE as char) like '0000-00-00%', null, a.LVDATE) DateFiled, coalesce(trim(b.LVNAME), '') LeaveType,
                                if(cast(a.START as char) like '0000-00-00%', null, a.START) DateStart, if(cast(a.END as char) like '0000-00-00%', null, a.END) DateEnd,
                                a.NO_DAYS NoOfDays, coalesce(trim(a.REASON), '') Reason
                         from {schema}.leave1 a left join {schema}.levtbl b on b.LVCODE = a.LVCODE
                         where a.EMPNUMBER = @EmpNumber
                         order by a.LVDATE desc";
        var data = await _sql.FetchData<AsghistLeaveModel, dynamic>(sql, new { EmpNumber = empNumber }, conn);
        return data ?? new List<AsghistLeaveModel>();
    }
}

public interface IAsghistDataAccess
{
    Task<List<AsghistEmployeeModel>> _02Search(string text, string? schema, string? conn);
    Task<AsghistEmployeeModel?> _02Employee(string empNumber, string? schema, string? conn);
    Task<List<AsghistMoveModel>> _02Moves(string empNumber, string? schema, string? conn);
    Task<List<AsghistLeaveModel>> _02Leaves(string empNumber, string? schema, string? conn);
}
