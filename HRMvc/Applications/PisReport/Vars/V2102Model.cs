using HRApiLibrary.Models._10_Pis.OPis;

namespace HRMvc.Applications.PisReport.Vars;

public class V2102Model
{
    public string?              Msg             { get; set; } = "";
    public bool                 IsLoading       { get; set; } = true;
    public string?              Action          { get; set; } = string.Empty;
    public string?              ModalCaption    { get; set; } = string.Empty;
    public bool?                ShowEntryModal  { get; set; } = false;
    public bool                 GroupByClient   { get; set; } = false;


    public List<OEmpmasModel>       OEmpmass    { get; set; } = [];
    public OEmpmasModel?            OEmpmas     { get; set; } = new();

    public List<R2102Model>         RepDtls     { get; set; } = [];
    public List<OEmpmasModel?>?     OEmployees  { get; set; } = new();
    public List<OEmpstatModel>      OEmpStatuses{ get; set; } = new();
    public OEmpstatModel?           OEmpStatus  { get; set; } = new();

}

public class R2102Model
{
    public string?   EmpNumber       { get; set; } = ""; 
    public string?   EmpName         { get; set; } = ""; 
    public string?   ClNumber        { get; set; } = "";
    public string?   ClName          { get; set; } = "";
    public string?   EmpStatus       { get; set; } = "";
    public byte[]? Logo              { get; set; } = null;

}
