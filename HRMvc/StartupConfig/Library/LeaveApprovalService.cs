using HRApiLibrary.DataAccess._10_Pis;
using HRApiLibrary.DataAccess._10_Pis.Interface;
using HRApiLibrary.Models._00_Main;
using HRApiLibrary.Models._10_Pis;

namespace HRMvc.StartupConfig.Library;

public class LeaveApprovalService(
    ILeaveapplicationDataAccess     lvapp,
    ILeaveapplicationdtlDataAccess  lvappdtl,
    IAttpunches1DataAccess          attPunches,
    ClientTerminalService           terminal)
{
    // -- false : no longer waiting at the level shown on screen, so nothing was changed --
    public async Task<bool> Approve(LeaveapplicationModel app, UserClaimsModel uc)
    {
        var current = await lvapp._02(app.Id, uc.SchemaUserPis, uc.Conn);
        if (current == null || current.Status != "F" || current.ApproverLevel != app.ApproverLevel) return false;

        var details = await lvappdtl._02ByLvApplicationId(app.Id, uc.SchemaUserPis, uc.Conn);
        await lvapp._03Approve(app, uc.EmpmasId, uc.SchemaUserPis, uc.Conn);

        // -- final approver ( level 2 ) : payable days go to Attpunches1 and the leave to the old PIS (leave1) --
        if (app.ApproverLevel == 2)
        {
            var days = (details ?? []).Where(d => d != null && d.IsPayableB && d.Date != null)
                                      .Select(d => (d!.Date!.Value, d.LeaveDayTypeId, AttPunchStatus.LV(d.LeaveDayTypeId)));
            var t = await terminal.GetAsync();
            await attPunches._01Approved(app.EmpmasId, days, uc.UserId, t.TimeZoneId, t.IpAddress, t.MacAddress, uc.SchemaUserPis, uc.Conn);
            await lvapp._01PostToOPis(app.Id, uc.EmpmasId, uc.SchemaUserPis, uc.OpisDb, uc.Conn);
        }
        return true;
    }
}
