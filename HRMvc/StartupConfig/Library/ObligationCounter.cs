using HRApiLibrary.DataAccess._10_Pis;
using HRApiLibrary.DataAccess._10_Pis.Interface;
using HRApiLibrary.Models._00_Main;

namespace HRMvc.StartupConfig.Library;

public record ObligationCounts(int Leave = 0, int Ob = 0, int Attendance = 0, int Ot = 0, int ChangeSchedule = 0, int ItemRequest = 0, int InvAdjustment = 0)
{
    public int Total => Leave + Ob + Attendance + Ot + ChangeSchedule + ItemRequest + InvAdjustment;

    public string Detail => string.Join(" · ", new[] { ("Leave", Leave), ("OB", Ob), ("Attendance", Attendance), ("OT", Ot), ("Change Schedule", ChangeSchedule), ("Item Request", ItemRequest), ("Adjustment", InvAdjustment) }
                                                .Where(x => x.Item2 > 0).Select(x => $"{x.Item1} {x.Item2}"));
}

// -- Requests waiting for the approval of the current user : same queries as 12/102 My Obligation. Scoped : one per circuit --
public class ObligationCounter(
    ILeaveapplicationDataAccess     lvapp,
    IObapplicationDataAccess        obapp,
    IAttreqhdrDataAccess            attreq,
    IOtreqhdrDataAccess             otreq,
    IAtttemplatereqhdrDataAccess    csreq,
    IInvrequesthdrDataAccess        invreq,
    IInvadjustmentDataAccess        invadj)
{
    private readonly SemaphoreSlim _gate = new(1, 1);

    public ObligationCounts Current { get; private set; } = new();
    public event Func<Task>? Changed;

    public async Task Refresh(UserClaimsModel uc)
    {
        bool changed;
        await _gate.WaitAsync();
        try
        {
            // -- Leave / OB approvers are matched by EmpmasId, the others by employee number --
            var mapped = (uc.EmpmasId ?? 0) > 0;
            var counts = new ObligationCounts(
                Leave          : mapped ? (await lvapp._02ForApproval_PerApprover(uc.EmpmasId, uc.SchemaUserPis, uc.Conn))?.Count ?? 0 : 0,
                Ob             : mapped ? (await obapp._02ForApproval_PerApprover(uc.EmpmasId, uc.SchemaUserPis, uc.Conn))?.Count ?? 0 : 0,
                Attendance     : (await attreq._02ForApproval_PerApprover(uc.OempNumber, uc.SchemaUserPis, uc.Conn))?.Count ?? 0,
                Ot             : (await otreq._02ForApproval_PerApprover(uc.OempNumber, uc.SchemaUserPis, uc.Conn))?.Count ?? 0,
                ChangeSchedule : (await csreq._02ForApproval_PerApprover(uc.OempNumber, uc.SchemaUserPis, uc.Conn))?.Count ?? 0,
                ItemRequest    : string.IsNullOrWhiteSpace(uc.OpisDb) ? 0 : (await invreq._02ForApproval(uc.UserId, uc.OpisDb, uc.SchemaUserPis, uc.Conn)).Count,
                InvAdjustment  : string.IsNullOrWhiteSpace(uc.OpisDb) ? 0 : (await invadj._02ForApproval(uc.UserId, uc.OpisDb, uc.SchemaUserPis, uc.Conn)).Count);

            changed = counts != Current;
            Current = counts;
        }
        finally { _gate.Release(); }

        if (changed && Changed != null)
            foreach (Func<Task> handler in Changed.GetInvocationList()) await handler();
    }
}
