using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;
namespace HRApiLibrary.DataAccess._10_Pis;

public class EmpDtrHdrDataAccess : IEmpDtrHdrDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;
    public EmpDtrHdrDataAccess(I_90_001_MySqlDataAccess sql) { _sql = sql; }

    // -- the locked copy first, else the draft; Status L = locked, O = draft --
    public async Task<EmpDtrHdrModel?> _02ByTrn(string trn, int payrollGrpId, string? schema, string? conn)
    {
        var p = new { Trn = trn, GrpId = payrollGrpId };
        var locked = (await _sql.FetchData<EmpDtrHdrModel, dynamic>($"select *, 0 EmpCount from {schema}.EmpDTRHdr where Trn = @Trn and PayrollGrpId = @GrpId", p, conn)).FirstOrDefault();
        if (locked is not null) return locked;
        return (await _sql.FetchData<EmpDtrHdrModel, dynamic>($"select *, 0 EmpCount from {schema}.TempEmpDTRHdr where Trn = @Trn and PayrollGrpId = @GrpId", p, conn)).FirstOrDefault();
    }

    public async Task<string?> _01Save(string trn, int payrollGrpId, DateTime attStart, DateTime attEnd, string user, List<EmpDtrDtlModel> rows, string? schema, string? conn)
    {
        var existing = await _02ByTrn(trn, payrollGrpId, schema, conn);
        if (existing is not null && existing.IsLocked) return "The attendance of this payroll group is already locked.";

        var p = new { Trn = trn, GrpId = payrollGrpId, Start = attStart.Date, End = attEnd.Date, User = user };
        if (existing is null)
            await _sql.ExecuteCmd($@"insert into {schema}.TempEmpDTRHdr (Trn, PayrollGrpId, AttStart, AttEnd, Status, ProcessedBy, ProcessedAt)
                                     values (@Trn, @GrpId, @Start, @End, 'O', @User, now())", p, conn);
        else
            await _sql.ExecuteCmd($@"update {schema}.TempEmpDTRHdr set AttStart = @Start, AttEnd = @End, ProcessedBy = @User, ProcessedAt = now()
                                     where Trn = @Trn and PayrollGrpId = @GrpId", p, conn);

        var id = (await _sql.FetchData<long, dynamic>($"select Id from {schema}.TempEmpDTRHdr where Trn = @Trn and PayrollGrpId = @GrpId", p, conn)).First();
        await _sql.ExecuteCmd($"delete from {schema}.TempEmpDTRDtl where HdrId = @Id", new { Id = id }, conn);

        foreach (var r in rows) r.HdrId = id;
        foreach (var chunk in rows.Chunk(500))
            await _sql.ExecuteCmd($@"insert into {schema}.TempEmpDTRDtl
                (HdrId, EmpmasId, DtrDate, DayType, Holiday, Kind, Remarks, Credit, DutyStart, DutyEnd, PunchInDate, PunchOutDate, PunchStatus, GracePrdMin,
                 LateMin, UndertimeMin, AbsentHrs, TardinessHrs, RegHrs, OvertimeHrs, NdRegHrs, NdOtHrs) values
                (@HdrId, @EmpmasId, @DtrDate, @DayType, @Holiday, @Kind, @Remarks, @Credit, @DutyStart, @DutyEnd, @PunchInDate, @PunchOutDate, @PunchStatus, @GracePrdMin,
                 @LateMin, @UndertimeMin, @AbsentHrs, @TardinessHrs, @RegHrs, @OvertimeHrs, @NdRegHrs, @NdOtHrs)", chunk.ToList(), conn);
        return null;
    }

    public async Task<string?> _03Lock(long id, string user, string? schema, string? conn)
    {
        var hdr = (await _sql.FetchData<EmpDtrHdrModel, dynamic>($"select *, 0 EmpCount from {schema}.TempEmpDTRHdr where Id = @Id", new { Id = id }, conn)).FirstOrDefault();
        if (hdr is null) return "Period not found or already locked.";

        var n = (await _sql.FetchData<long, dynamic>($"select count(*) from {schema}.TempEmpDTRDtl where HdrId = @Id", new { Id = id }, conn)).FirstOrDefault();
        if (n == 0) return "Nothing to lock. Process the attendance of this period first.";

        await _sql.ExecuteCmd($@"
            insert ignore into {schema}.EmpDTRHdr (Id, Trn, PayrollGrpId, AttStart, AttEnd, Status, ProcessedBy, ProcessedAt, LockedBy, LockedAt, PushedAt)
                select Id, Trn, PayrollGrpId, AttStart, AttEnd, 'L', ProcessedBy, ProcessedAt, @User, now(), null from {schema}.TempEmpDTRHdr where Id = @Id;
            insert ignore into {schema}.EmpDTRDtl select * from {schema}.TempEmpDTRDtl where HdrId = @Id;
            delete from {schema}.TempEmpDTRDtl where HdrId = @Id;
            delete from {schema}.TempEmpDTRHdr where Id = @Id;", new { Id = id, User = user }, conn);
        return null;
    }

    public async Task<string?> _03Unlock(long id, string? schema, string? conn)
    {
        var hdr = (await _sql.FetchData<EmpDtrHdrModel, dynamic>($"select *, 0 EmpCount from {schema}.EmpDTRHdr where Id = @Id", new { Id = id }, conn)).FirstOrDefault();
        if (hdr is null) return "Period not found.";
        if (hdr.PushedAt is not null) return "This period was already pushed to payroll and can no longer be unlocked.";

        await _sql.ExecuteCmd($@"
            insert ignore into {schema}.TempEmpDTRHdr (Id, Trn, PayrollGrpId, AttStart, AttEnd, Status, ProcessedBy, ProcessedAt, LockedBy, LockedAt, PushedAt)
                select Id, Trn, PayrollGrpId, AttStart, AttEnd, 'O', ProcessedBy, ProcessedAt, '', null, null from {schema}.EmpDTRHdr where Id = @Id;
            insert ignore into {schema}.TempEmpDTRDtl select * from {schema}.EmpDTRDtl where HdrId = @Id;
            delete from {schema}.EmpDTRDtl where HdrId = @Id;
            delete from {schema}.EmpDTRHdr where Id = @Id;", new { Id = id }, conn);
        return null;
    }
}

public interface IEmpDtrHdrDataAccess
{
    Task<EmpDtrHdrModel?> _02ByTrn(string trn, int payrollGrpId, string? schema, string? conn);
    Task<string?>         _01Save(string trn, int payrollGrpId, DateTime attStart, DateTime attEnd, string user, List<EmpDtrDtlModel> rows, string? schema, string? conn);
    Task<string?>         _03Lock(long id, string user, string? schema, string? conn);
    Task<string?>         _03Unlock(long id, string? schema, string? conn);
}
