namespace HRApiLibrary.Models._10_Pis;

public class EmpDtrDtlModel
{
    public long      HdrId        { get; set; }
    public int       EmpmasId     { get; set; }
    public DateTime  DtrDate      { get; set; }
    public string    DayType      { get; set; } = string.Empty;
    public string    Holiday      { get; set; } = string.Empty;
    public string    Kind         { get; set; } = string.Empty;
    public string    Remarks      { get; set; } = string.Empty;
    public double    Credit       { get; set; } = 1;
    public string    DutyStart    { get; set; } = string.Empty;
    public string    DutyEnd      { get; set; } = string.Empty;
    public DateTime? PunchInDate  { get; set; }
    public DateTime? PunchOutDate { get; set; }
    public string    PunchStatus  { get; set; } = "-";
    public int       GracePrdMin  { get; set; }
    public double    LateMin      { get; set; }
    public double    UndertimeMin { get; set; }
    public double    AbsentHrs    { get; set; }
    public double    TardinessHrs { get; set; }
    public double    RegHrs       { get; set; }
    public double    OvertimeHrs  { get; set; }
    public double    NdRegHrs     { get; set; }
    public double    NdOtHrs      { get; set; }
}
