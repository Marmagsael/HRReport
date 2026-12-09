namespace HRMvc.Applications.PisReport.Vars;

// Report Issuance (uniform): mockup until the day-count rules are confirmed
public class V2211Model
{
    public string?              Msg                 { get; set; } = "";
    public bool                 IsLoading           { get; set; } = true;
    public string?              Action              { get; set; } = "";
    public string               EmployeeName        { get; set; } = "";
    public bool                 ShowQualifiedOnly   { get; set; } = false;
    public List<R2211Model>     RepDtls             { get; set; } = [];
    public IEnumerable<R2211Model> SelectedRows     { get; set; } = [];
}


public class R2211Model
{
    public string?   EmpNumber          { get; set; } = "";
    public string?   EmpName            { get; set; } = "";
    public DateTime? LastIssuance       { get; set; }
    public int?      DaysLeaved         { get; set; }
    public int?      DaysFloating       { get; set; }
    public int?      DaysSuspended      { get; set; }
    public int?      UnworkedDays       { get; set; }
    public int?      DaysFromIssuance   { get; set; }
    public int?      DaysWorked         { get; set; }
    public bool      IsQualified        { get; set; }
}
