namespace HRMvc.Applications.PisReport.Vars;

public class V2216Model
{
    public string?          Msg             { get; set; } = "";
    public bool             IsLoading       { get; set; } = true;
    public string?          Action          { get; set; } = "";
    public DateTime?        StartDate       { get; set; } = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
    public DateTime?        EndDate         { get; set; } = DateTime.Today;
    public string           OrderBy         { get; set; } = "Date";
    public List<string>     OrderByOptions  { get; set; } = ["Date", "Employee Name", "Client Name"];
    public List<R2216Model> RepDtls         { get; set; } = [];
}

public class R2216Model
{
    public DateTime? VerDate    { get; set; }
    public string?   DevNumber  { get; set; } = "";
    public string?   ClNumber   { get; set; } = "";
    public string?   ClName     { get; set; } = "";
    public string?   EmpNumber  { get; set; } = "";
    public string?   EmpName    { get; set; } = "";
    public string?   Remarks    { get; set; } = "";
}
