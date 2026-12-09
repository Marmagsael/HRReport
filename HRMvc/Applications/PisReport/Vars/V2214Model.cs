namespace HRMvc.Applications.PisReport.Vars;

public class V2214Model
{
    public string?              Msg       { get; set; } = "";
    public bool                 IsLoading { get; set; } = true;
    public string?              Action    { get; set; } = "";

    // Current employee details
    public string?              EmpNumber { get; set; } = "";
    public string?              EmpName   { get; set; } = "";
    public string?              EmpStatus { get; set; } = "";
    public string?              ClName    { get; set; } = "";

    public List<R2214Model>     RepDtls   { get; set; } = [];
}


public class R2214Model
{
    public string?   ControlNumber  { get; set; } = "";
    public DateTime? DatePrepared   { get; set; }
    public string?   ClName         { get; set; } = "";
    public string?   Violation      { get; set; } = "";
    public DateTime? DateCommitted  { get; set; }
    public string?   Penalty        { get; set; } = "";
}
