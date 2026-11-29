using HRApiLibrary.DataAccess._90_Utils.Interface;

namespace HRApiLibrary.Modules._LeaveObConflict;

public class DA_LeaveObConflict : IDA_LeaveObConflict
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public DA_LeaveObConflict(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    // -- Every leave and OB of the employee on those dates, from the new PIS (portal and HR) and the old PIS (leave1 / ob1).
    //    Give EmpmasId (portal) or EmpNumber (HR); the other one is looked up in {PisDb}.Empmas. --
    public async Task<List<M_LeaveObHit>> _02(M_LeaveObCheck q, string pisdb, string opisdb, string conn)
    {
        var emps = await _sql.FetchData<M_Emp, dynamic>(
            $@"select Id, trim(EmpNumber) EmpNumber from {pisdb}.Empmas
               where (@EmpmasId > 0 and Id = @EmpmasId) or (@EmpmasId = 0 and trim(EmpNumber) = @EmpNumber)",
            new { q.EmpmasId, EmpNumber = (q.EmpNumber ?? "").Trim() }, conn) ?? [];

        var empNumber = !string.IsNullOrWhiteSpace(q.EmpNumber) ? q.EmpNumber.Trim() : emps.FirstOrDefault()?.EmpNumber ?? "";
        var ids       = emps.Select(e => e.Id).DefaultIfEmpty(-1).ToList();

        var p = new
        {
            Ids = ids, EmpNumber = empNumber, Start = q.Start.Date, End = q.End.Date,
            q.ExceptLvaId, q.ExceptObaId, ExceptLvNumber = q.ExceptLvNumber ?? "", ExceptObNumber = q.ExceptObNumber ?? "",
            LeaveStart = q.ExceptApprovedLeave?.Start.Date, LeaveEnd = q.ExceptApprovedLeave?.End.Date, LeaveCode = q.ExceptApprovedLeave?.LeaveCode?.Trim(),
            ObStart = q.ExceptApprovedOb?.Start.Date, ObEnd = q.ExceptApprovedOb?.End.Date
        };

        var hits = new List<M_LeaveObHit>();

        hits.AddRange(await _sql.FetchData<M_LeaveObHit, dynamic>(
            $@"select 'Leave' Kind, LvStart `Start`, LvEnd `End`, Status from {pisdb}.Leaveapplication
               where EmpmasId in @Ids and ifnull(Status, '') not in ('C', 'D') and Id <> @ExceptLvaId
                     and date(LvStart) <= @End and date(LvEnd) >= @Start
                     and not (@LeaveStart is not null and Status = 'A' and date(LvStart) = @LeaveStart and date(LvEnd) = @LeaveEnd
                              and LeaveTypeId in (select Id from {pisdb}.Leavetype where trim(Code) = @LeaveCode))", p, conn) ?? []);

        hits.AddRange(await _sql.FetchData<M_LeaveObHit, dynamic>(
            $@"select 'OB' Kind, ObStart `Start`, ObEnd `End`, Status from {pisdb}.ObApplication
               where EmpmasId in @Ids and ifnull(Status, '') not in ('C', 'D') and Id <> @ExceptObaId
                     and date(ObStart) <= @End and date(ObEnd) >= @Start
                     and not (@ObStart is not null and Status = 'A' and date(ObStart) = @ObStart and date(ObEnd) = @ObEnd)", p, conn) ?? []);

        if (empNumber != "")
        {
            // -- a record in the old PIS is already final --
            var old = new List<M_LeaveObHit>();
            old.AddRange(await _sql.FetchLegacy<M_LeaveObHit, dynamic>(
                $@"select 'Leave' Kind, `START` `Start`, `END` `End`, 'A' Status from {opisdb}.leave1
                   where EMPNUMBER = @EmpNumber and `START` <= @End and `END` >= @Start and LVNUMBER <> @ExceptLvNumber", p, conn) ?? []);
            old.AddRange(await _sql.FetchLegacy<M_LeaveObHit, dynamic>(
                $@"select 'OB' Kind, `START` `Start`, `END` `End`, 'A' Status from {opisdb}.ob1
                   where EMPNUMBER = @EmpNumber and `START` <= @End and `END` >= @Start and OBNUMBER <> @ExceptObNumber", p, conn) ?? []);

            // -- an approved application is also posted in the old PIS : show it once --
            hits.AddRange(old.Where(o => !hits.Any(h => h.Kind == o.Kind && h.Start?.Date == o.Start?.Date && h.End?.Date == o.End?.Date)));
        }

        return hits.OrderBy(h => h.Start).ToList();
    }

    public static string Describe(IEnumerable<M_LeaveObHit> hits) => string.Join("; ", hits.Select(h =>
    {
        var dates  = h.Start?.Date == h.End?.Date ? $"{h.Start:MMM dd, yyyy}" : $"{h.Start:MMM dd, yyyy} to {h.End:MMM dd, yyyy}";
        var status = h.Status?.Trim() switch { "S" => "Saved", "F" => "For Approval", "A" => "Approved", "R" => "Returned", _ => h.Status };
        return $"{h.Kind} {dates} ({status})";
    }));

    private class M_Emp
    {
        public int     Id        { get; set; }
        public string? EmpNumber { get; set; }
    }
}

public interface IDA_LeaveObConflict
{
    Task<List<M_LeaveObHit>> _02(M_LeaveObCheck q, string pisdb, string opisdb, string conn);
}

public class M_LeaveObCheck
{
    public int       EmpmasId       { get; set; }
    public string?   EmpNumber      { get; set; }
    public DateTime  Start          { get; set; }
    public DateTime  End            { get; set; }

    // -- the record being edited does not block itself --
    public int       ExceptLvaId    { get; set; }
    public int       ExceptObaId    { get; set; }
    public string?   ExceptLvNumber { get; set; }
    public string?   ExceptObNumber { get; set; }
    public (DateTime Start, DateTime End, string? LeaveCode)? ExceptApprovedLeave { get; set; }
    public (DateTime Start, DateTime End)?                    ExceptApprovedOb    { get; set; }
}

public class M_LeaveObHit
{
    public string    Kind   { get; set; } = "";
    public DateTime? Start  { get; set; }
    public DateTime? End    { get; set; }
    public string?   Status { get; set; }
}
