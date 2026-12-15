using HRApiLibrary.DataAccess._90_Utils.Interface;

namespace HRApiLibrary.Modules._2213O;

public class DA_2213O : IDA_2213O
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public DA_2213O(I_90_001_MySqlDataAccess sql) { _sql = sql; }

    // -- every leave of the old PIS (leave1) that has at least one day inside the dates.
    //    levtbl has no unique key, so its name is read by sub-query : a join would repeat the leave --
    public async Task<List<M2213_Leave>> _02OnLeave(DateTime from, DateTime to, string opis, string conn)
    {
        string sql = $@"select trim(l.LVNUMBER) ControlNo, l.LVDATE DateFiled, trim(ifnull(l.EMPNUMBER, '')) EmpNumber,
                               concat(trim(ifnull(e.EmpLastNm, '')), ', ', trim(ifnull(e.EmpFirstNm, '')), ' ', trim(ifnull(e.EmpMidNm, ''))) EmpName,
                               trim(ifnull(l.LVCODE, '')) LeaveCode,
                               (select max(trim(t.LVNAME)) from {opis}.levtbl t where t.LVCODE = l.LVCODE) LeaveName,
                               l.`START` DateStart, l.`END` DateEnd, ifnull(l.NO_DAYS, 0) NoDays,
                               trim(ifnull(l.WITHPAY, '')) WithPayCode, trim(ifnull(l.REASON, '')) Reason
                        from   {opis}.leave1 l
                               left join {opis}.empmas e on e.EmpNumber = l.EMPNUMBER
                        where  l.`mode` = 'L' and l.`START` <= @To and l.`END` >= @From
                        order by EmpName, l.`START`, l.LVNUMBER";
        return await _sql.FetchLegacy<M2213_Leave, dynamic>(sql, new { From = from.Date, To = to.Date }, conn) ?? [];
    }

    public async Task<List<M2213_LeaveType>> _02LeaveTypes(string opis, string conn)
        => await _sql.FetchLegacy<M2213_LeaveType, dynamic>(
            $"select trim(LVCODE) Code, max(trim(LVNAME)) Name from {opis}.levtbl group by trim(LVCODE) order by Name", new { }, conn) ?? [];
}

public interface IDA_2213O
{
    Task<List<M2213_Leave>>     _02OnLeave(DateTime from, DateTime to, string opis, string conn);
    Task<List<M2213_LeaveType>> _02LeaveTypes(string opis, string conn);
}

public class M2213_Leave
{
    public string       ControlNo   { get; set; } = "";
    public DateTime?    DateFiled   { get; set; }
    public string       EmpNumber   { get; set; } = "";
    public string       EmpName     { get; set; } = "";
    public string       LeaveCode   { get; set; } = "";
    public string?      LeaveName   { get; set; }
    public DateTime?    DateStart   { get; set; }
    public DateTime?    DateEnd     { get; set; }
    public double       NoDays      { get; set; }
    public string       WithPayCode { get; set; } = "";
    public string       Reason      { get; set; } = "";

    public string LeaveType => string.IsNullOrEmpty(LeaveName) ? LeaveCode : LeaveName;
    public string WithPay   => WithPayCode.ToUpperInvariant() switch { "Y" or "1" => "Yes", "N" or "0" => "No", _ => "" };
}

public class M2213_LeaveType
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
}
