using HRApiLibrary.Models._10_Pis.OPis;

namespace HRMvc.Applications.PisReport.Vars;

public class V2206Model
{
    public string?              Msg              { get; set; } = "";
    public bool                 IsLoading        { get; set; } = true;
    public string?              Action           { get; set; } = "";
    public List<OClientModel>   Clients          { get; set; } = [];
    public string?              SelectedClNumber { get; set; }
    public List<R2206Model>     RepDtls          { get; set; } = [];
}

public class R2206Model
{
    public string?   EmpNumber      { get; set; } = "";
    public string?   EmpName        { get; set; } = "";
    public string?   Designation    { get; set; } = "";
    public string?   ShiftTime      { get; set; } = "";

    // Firearms information
    public string?   FirearmKind    { get; set; } = "";
    public string?   FirearmMakeCal { get; set; } = "";
    public string?   FirearmSerial  { get; set; } = "";
    public DateTime? LicValidity    { get; set; }
}
