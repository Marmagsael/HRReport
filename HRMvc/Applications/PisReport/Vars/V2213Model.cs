namespace HRMvc.Applications.PisReport.Vars;

public class V2213Model
{
    public string?          Msg         { get; set; } = "";
    public bool             IsLoading   { get; set; } = true;
    public string?          Action      { get; set; } = "";
    public DateTime?        StartDate   { get; set; } = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
    public DateTime?        EndDate     { get; set; } = DateTime.Today;
    public List<R2213Model> RepDtls     { get; set; } = [];
}

public class R2213Model
{
    public string?   EmpNumber      { get; set; } = "";
    public string?   EmpName        { get; set; } = "";
    public string?   ControlNumber  { get; set; } = "";
    public DateTime? DateFiled      { get; set; }
    public string?   LeaveType      { get; set; } = "";
    public DateTime? DateStart      { get; set; }
    public DateTime? DateEnd        { get; set; }
    public double?   NoOfDays       { get; set; }
}
