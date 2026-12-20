using HRApiLibrary.Models._10_Pis;

namespace HRMvc.Applications.PisModules.Vars
{
    public class V2428Model
    {
        public bool         IsApprover      { get; set; } = false;

        public string?      Pisdb           { get; set; } = string.Empty;
        public string?      PisSchema       { get; set; } = string.Empty;
        public string?      Conn            { get; set; } = string.Empty;

        public string?      Action          { get; set; } = string.Empty;
        public bool         IsLoading       { get; set; } = true;
        public string?      ModalCaption    { get; set; } = string.Empty;
        public bool         ShowEntryModal  { get; set; } = false;
        public bool         IsEdit          { get; set; } = false;

        public string?      TargetErrorMsg   { get; set; } = string.Empty;
        public string?      DateErrorMsg     { get; set; } = string.Empty;
        public string?      LineErrorMsg     { get; set; } = string.Empty;

        public InvrequesthdrModel          Hdr         { get; set; } = new();
        public List<InvrequesthdrModel>    Hdrs        { get; set; } = new();
        public List<InvrequestdtlModel>    Lines       { get; set; } = new();

        public List<InvitemsModel>          Items       { get; set; } = new();
        public List<InvapproverModel>       Approvers   { get; set; } = new();
        public List<InvuomModel>            Uoms        { get; set; } = new();
        public List<RdivisionModel>         Divs        { get; set; } = new();
        public List<RdepartmentModel>       Depts       { get; set; } = new();
        public List<RsectionModel>          Secs        { get; set; } = new();

        public string UomTextByCode(string? code, decimal? qty)
        {
            code = code?.Trim();
            if (string.IsNullOrEmpty(code)) return "";
            var u = Uoms.FirstOrDefault(x => string.Equals(x.CodeS?.Trim(), code, StringComparison.OrdinalIgnoreCase));
            if (u == null) return code;
            return (qty ?? 0) > 1 && !string.IsNullOrWhiteSpace(u.CodeM) ? u.CodeM!.Trim() : u.CodeS!.Trim();
        }

        public string UomText(int? itemId, decimal? qty)
        {
            var code = Items.FirstOrDefault(x => x.Id == itemId)?.uom?.Trim();
            if (string.IsNullOrEmpty(code)) return "";
            var u = Uoms.FirstOrDefault(x => string.Equals(x.CodeS?.Trim(), code, StringComparison.OrdinalIgnoreCase));
            if (u == null) return code;
            return (qty ?? 0) > 1 && !string.IsNullOrWhiteSpace(u.CodeM) ? u.CodeM!.Trim() : u.CodeS!.Trim();
        }
    }
}
