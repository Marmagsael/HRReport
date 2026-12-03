namespace HRMvc.Applications.PisReport.Vars;

// Personnel Assignment History: mockup, no data access yet
public class V2209Model
{
    public string?                  Msg             { get; set; } = "";
    public bool                     IsLoading       { get; set; } = true;
    public string?                  Action          { get; set; } = string.Empty;

    // Search Employee window
    public bool                     ShowSearch      { get; set; } = false;
    public string                   SearchText      { get; set; } = "";
    public List<R2209Employee>      SearchResults   { get; set; } = [];

    // Current employee details
    public R2209Employee?           Employee        { get; set; }

    // Histories of the selected employee
    public List<R2209History>        Histories       { get; set; } = [];
    public List<R2209Leave>         Leaves          { get; set; } = [];
}

public class R2209Employee   { public string EmpNumber { get; set; } = ""; public string EmpName { get; set; } = ""; public string Status { get; set; } = ""; public string ClName { get; set; } = ""; }

// one row of the top grid : an assignment, beside the recall / RTU that ended it (like the FoxPro screen)
public class R2209History
{
    public string    ClName         { get; set; } = "";
    public string    AsgControlNo   { get; set; } = "";
    public DateTime? AsgDate        { get; set; }

    public string    RecControlNo   { get; set; } = "";
    public DateTime? RecDate        { get; set; }
    public DateTime? ReportOn       { get; set; }
    public string    Reason         { get; set; } = "";
}

public class R2209Leave      { public string ControlNo { get; set; } = ""; public DateTime? DateFiled { get; set; } public string LeaveType { get; set; } = ""; public DateTime? DateStart { get; set; } public DateTime? DateEnd { get; set; } public double? NoOfDays { get; set; } public string Reason { get; set; } = ""; }
