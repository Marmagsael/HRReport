namespace HRMvc.Applications.PisReport.Vars;

public class V2212Model
{
    public string?          Action      { get; set; } = "";
    public DateTime         StartDate   { get; set; } = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
    public DateTime         EndDate     { get; set; } = DateTime.Today;
    public List<R2212Model> RepDtls     { get; set; } = [];
}


public class R2212Model
{
    public string? EmpNumber    { get; set; }="";
    public string? EmpName      { get; set; }="";
    public DateTime? MovDate    { get; set; }
    public string? ClName       { get; set; }="";
    public string? Remarks      { get; set; }="";
    public byte[]? Logo         { get; set; } = null;

    // Added -----------------------------------
    public string? EmpLastNm { get; set; } = "";
    public string? EmpFirstNm { get; set; } = "";

}
