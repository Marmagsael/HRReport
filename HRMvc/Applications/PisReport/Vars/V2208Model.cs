namespace HRMvc.Applications.PisReport.Vars;

public class V2208Model
{
    public string?          Msg         { get; set; } = "";
    public bool             IsLoading   { get; set; } = true;
    public string?          Action      { get; set; } = "";
    public DateTime?        StartDate   { get; set; } = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
    public DateTime?        EndDate     { get; set; } = DateTime.Today;
    public List<R2208Model> RepDtls     { get; set; } = [];
}

public class R2208Model
{
    public string?   EmpNumber      { get; set; } = "";
    public string?   EmpName        { get; set; } = "";
    public string?   RecallNumber   { get; set; } = "";
    public DateTime? RecallDate     { get; set; }
    public string?   Reason         { get; set; } = "";
    public string?   ClNumber       { get; set; } = "";
    public string?   ClName         { get; set; } = "";
}
