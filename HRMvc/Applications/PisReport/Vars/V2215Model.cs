namespace HRMvc.Applications.PisReport.Vars;

public class V2215Model
{
    public string?              Msg       { get; set; } = "";
    public bool                 IsLoading { get; set; } = true;
    public string?              Action    { get; set; } = "";
    public DateTime             StartDate { get; set; } = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
    public DateTime             EndDate   { get; set; } = DateTime.Today;
    public List<R2215Model>     RepDtls   { get; set; } = [];
}


public class R2215Model
{
    public string?   EmpNumber      { get; set; } = "";
    public string?   EmpName        { get; set; } = "";
    public DateTime? DateHired      { get; set; }
    public string?   PositionName   { get; set; } = "";
    public string?   ClNumber       { get; set; } = "";
    public string?   ClName         { get; set; } = "";
    public string?   EmpStatus      { get; set; } = "";
    public int       DevCount       { get; set; }
    public byte[]?   Logo           { get; set; } = null;
}
