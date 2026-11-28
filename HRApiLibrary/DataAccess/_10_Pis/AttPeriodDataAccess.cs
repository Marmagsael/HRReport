using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;
namespace HRApiLibrary.DataAccess._10_Pis;

public class AttPeriodDataAccess : IAttPeriodDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;
    public AttPeriodDataAccess(I_90_001_MySqlDataAccess sql) { _sql = sql; }

    public async Task<AttPeriodModel?> _02Current(string? opay, string? conn)
    {
        var sql = $@"select trim(pyear) PYear, trim(pmonth) PMonth, trim(prd) Prd, attStart AttStart, attEnd AttEnd, Status
                     from {opay}.payrollprd order by pyear desc, pmonth desc, prd desc limit 1";
        return (await _sql.FetchLegacy<AttPeriodModel, dynamic>(sql, new { }, conn)).FirstOrDefault();
    }

    public async Task<List<AttPeriodGroupRow>> _02Groups(AttPeriodModel period, string? opay, string? pis, string? conn)
    {
        var like = new { Like = period.TrnPrefix + "%" };
        var groups = await _sql.FetchLegacy<AttPeriodGroupRow, dynamic>(
            $"select Id, trim(Code) Code, Name, Status GroupStatus from {opay}.payrollgrp order by (Status = 'A') desc, Code", new { }, conn);

        async Task<HashSet<string>> Trns(string sql) =>
            (await _sql.FetchLegacy<string, dynamic>(sql, like, conn)).Select(x => x.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var amsLocked = await Trns($"select Trn from {pis}.EmpDTRHdr where Trn like @Like");
        var amsDraft  = await Trns($"select Trn from {pis}.TempEmpDTRHdr where Trn like @Like");
        var payLocked = await Trns($"select trn from {opay}.paymainhdr where trn like @Like");
        var payDraft  = await Trns($"select trn from {opay}.tmppaymainhdr where trn like @Like");

        foreach (var g in groups)
        {
            g.Trn       = period.TrnPrefix + g.Id.ToString("D5");
            g.AmsStatus = amsLocked.Contains(g.Trn) ? "L" : amsDraft.Contains(g.Trn) ? "D" : "N";
            g.PayStatus = payLocked.Contains(g.Trn) ? "L" : payDraft.Contains(g.Trn) ? "D" : "N";
        }
        return groups;
    }

    public async Task<string?> _03Lock(string? opay, string? pis, string? conn)
    {
        var current = await _02Current(opay, conn);
        if (current is null) return "No period to lock.";
        if (current.Status == "L") return "The period is already locked.";

        await _sql.ExecuteLegacyCmd($"update {opay}.payrollprd set Status = 'L' where pyear = @Y and pmonth = @M and prd = @Prd", new { Y = current.PYear, M = current.PMonth, Prd = current.Prd }, conn);
        return null;
    }

    public async Task<string?> _03Open(int year, int month, string prd, DateTime attStart, DateTime attEnd, string? opay, string? pis, string? conn)
    {
        if (attEnd < attStart) return "End date must not be earlier than Start date.";

        var current = await _02Current(opay, conn);
        bool samePeriod = current is not null && current.PYear?.Trim() == year.ToString("0000") && current.PMonth?.Trim().PadLeft(2, '0') == month.ToString("00") && current.Prd?.Trim().PadLeft(2, '0') == prd.Trim().PadLeft(2, '0');
        if (current is not null && current.Status != "L" && !samePeriod)
        {
            var rows = await _02Groups(current, opay, pis, conn);
            var payLocked = rows.Count(r => r.PayStatus == "L");
            if (payLocked > 0) return $"The current period {current.TrnPrefix.TrimEnd('-')} has {payLocked} payroll group(s) already locked in Payroll. Lock the period first.";
        }

        var p = new { Y = year.ToString("0000"), M = month.ToString("00"), Prd = prd.Trim().PadLeft(2, '0'), Start = attStart.Date, End = attEnd.Date };
        await _sql.ExecuteLegacyCmd($@"delete from {opay}.payrollprd;
                                       insert into {opay}.payrollprd (pyear, pmonth, prd, attStart, attEnd, Status) values (@Y, @M, @Prd, @Start, @End, 'O');", p, conn);
        return null;
    }
}

public interface IAttPeriodDataAccess
{
    Task<AttPeriodModel?>         _02Current(string? opay, string? conn);
    Task<List<AttPeriodGroupRow>> _02Groups(AttPeriodModel period, string? opay, string? pis, string? conn);
    Task<string?>                 _03Lock(string? opay, string? pis, string? conn);
    Task<string?>                 _03Open(int year, int month, string prd, DateTime attStart, DateTime attEnd, string? opay, string? pis, string? conn);
}
