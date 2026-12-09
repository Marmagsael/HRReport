namespace HRMvc.Applications.PisReport.Vars;

public class V2109Model
{
    public string?          Action      { get; set; } = "";
    public bool             IsLoading   { get; set; } = false;
    public DateTime?        StartDate   { get; set; } = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
    public DateTime?        EndDate     { get; set; } = DateTime.Today;
    public List<R2109Model> RepDtls     { get; set; } = [];
}

public class R2109Model
{
    public string?      EmpNumber   { get; set; } = "";
    public string?      EmpName     { get; set; } = "";
    public DateTime?    MovDate     { get; set; }
    public string?      MovMode     { get; set; } = "";
    public string?      MovNumber   { get; set; } = "";
    public string?      ClNumber    { get; set; } = "";
    public string?      ClName      { get; set; } = "";
    public string?      Remarks     { get; set; } = "";
}
