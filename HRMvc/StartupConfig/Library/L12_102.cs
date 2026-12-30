using HRApiLibrary.DataAccess._10_Pis;
using HRApiLibrary.DataAccess._10_Pis.Interface;
using HRApiLibrary.DataAccess._10_Pis.OPis;
using HRApiLibrary.Models._00_Main;
using HRApiLibrary.Models._10_Pis.OPis;
using HRMvc.Applications.Vars;
using HRMvc.Views.BlazorPages._01MyProfile;

namespace HRMvc.StartupConfig.Library;

public class L12_102
{
    private readonly IOEmpmasDataAccess _OEmpmas;
    private readonly IAtttemplateDataAccess _attTemplate; 
    private readonly IAttpunches1DataAccess _attpunches1;

    private readonly HRApiLibrary.Modules._12008O.IDA_12008O _zone;

    private readonly HRApiLibrary.Modules._LeaveObConflict.IDA_LeaveObConflict _leaveOb;

    public L12_102(HRApiLibrary.Modules._12008O.IDA_12008O zone,
                   HRApiLibrary.Modules._LeaveObConflict.IDA_LeaveObConflict leaveOb,
                   IOEmpmasDataAccess OEmpmas, 
                   IAtttemplateDataAccess attTemplate, 
                   IAttpunches1DataAccess attpunches1)
    {
        _zone           = zone;
        _leaveOb        = leaveOb;
        _OEmpmas        = OEmpmas;
        _attTemplate    = attTemplate;
        _attpunches1     = attpunches1;
    }

    public async Task<List<OEmpmasModel?>?> _02OEmpmass(UserClaimsModel uc)
    {
        var empnumber   = uc.OempNumber; 
        var pisdb       = uc.OpisDb; 
        var conn        = uc.Conn;
        
        var empass = await _OEmpmas._02(empnumber??"",pisdb??"", conn??"");
        return empass; 
    }

    public async Task<V12_102?>? V12_102(UserClaimsModel uc)
    {
        V12_102? v12_102 = new V12_102();

        //--- _131MyAttendance Template -----------------------------// 
        var empmasid        = uc.UserId;
        var pisdb           = uc.SchemaUserPis; 
        var conn            = uc.Conn;
        var Atttemplates    = await _attTemplate._02s(empmasid, pisdb, conn);
        if(Atttemplates.Count < 1 )
        {
            var res = await _attTemplate._02NoSchedule(empmasid, pisdb, conn);
            Atttemplates.Add(res); 
        }
        v12_102.Atttemplates = Atttemplates;

        // --- Punches  -----------------------------//
            //--- Get Last 7 Days Punches -----------------//
            var Attpunches1_7days = await _attpunches1._02LastPunches(empmasid, 7, pisdb, conn); 

            //--- Get Puches without Out -----------------//
            var Attpunches1_Wo_Out = await _attpunches1._02NoPunchOut(empmasid, pisdb, conn); 

        v12_102.Attpunches1_7days   = Attpunches1_7days;
        v12_102.Attpunches1_Wo_Out  = Attpunches1_Wo_Out;
        
        //--- Set Current Punch as the Latest Punch in the Last 7 Days ---//
        if(v12_102.Attpunches1_7days.Count < 1) 
        {
            v12_102.Attpunches1_Current = new();
            v12_102.Attpunches1_Current.Status = "-";
        }

        else    
        {
            v12_102.Attpunches1_Current = v12_102.Attpunches1_7days.FirstOrDefault();
            
            var zone = await _zone._02CompanyZone(pisdb!, conn!);
            var now  = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zone);
            var max  = await _zone._02MaxPunchHours(pisdb!, conn!);

            // -- closed, or the IN is older than the company limit : the next punch is a new IN --
            if(v12_102.Attpunches1_Current.Status == "L"
               || HRApiLibrary.Modules._12008O.DA_12008O.PunchIsExpired(v12_102.Attpunches1_Current.PunchInDate, now, max))
            {
                v12_102.Attpunches1_Current = new();
                v12_102.Attpunches1_Current.EmpmasId    = empmasid;
                v12_102.Attpunches1_Current.PunchInDate = now.Date;
                v12_102.Attpunches1_Current.Status = "-";
            }
        }
        //var ac = v12_102.Attpunches1_Current;    
        //Console.WriteLine($"PunchInDate : {ac.PunchInDate}"); 




        var today = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, await _zone._02CompanyZone(pisdb!, conn!)).Date;
        var hits  = await _leaveOb._02(new() { EmpmasId = Math.Max(uc.EmpmasId ?? 0, 0), EmpNumber = uc.OempNumber, Start = today, End = today },
                                       pisdb!, uc.OpisDb!, conn!);
        v12_102.TodayLeaveOb = hits.Where(h => h.Status?.Trim() == "A").ToList();

        return v12_102;
    }
    
}
