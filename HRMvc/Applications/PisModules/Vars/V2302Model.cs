using HRApiLibrary.Models._10_Pis.OPis;

namespace HRMvc.Applications.PisModules.Vars
{
    public class V2302Model
    {
        public string?      Pisdb                           { get; set; } = string.Empty;
        public int          UserId                          { get; set; }
        public string?      OPisdb                          { get; set; } = string.Empty;
        public string?      Maindb                          { get; set; } = string.Empty;
        public string?      Mainpisdb                       { get; set; } = string.Empty;
        public string?      UserName                        { get; set; } = string.Empty;
        public string?      Conn                            { get; set; } = string.Empty;




        public string?      Action                          { get; set; } = string.Empty;
        public bool         IsLoading                       { get; set; } = true;
        public bool?        UcLoaded                        { get; set; } = false;

        public string?      ModalCaption                    { get; set; } = string.Empty;
        public bool         ShowSearchModal                 { get; set; } = false;




        public OEmpmasModel? OEmpmas                        { get; set; } = new();
        public List<OEmpmasModel?>? OEmployees              { get; set; } = new();
        public List<OEmpstatModel?>? OEmpStatuses           { get; set; } = new();
        public OEmpstatModel?       OEmpStatus              { get; set; } = new();
        public string NewStatus                             { get; set; } =  string.Empty;
        public string? SelectedEmpNumber                    { get; set; }
        public Func<Task>? OnEmployeeSelected               { get; set; }

    }
}
