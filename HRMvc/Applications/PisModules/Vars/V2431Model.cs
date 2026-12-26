using HRApiLibrary.Models._10_Pis;

namespace HRMvc.Applications.PisModules.Vars
{
    public class V2431Model
    {
        public string?      Pisdb           { get; set; } = string.Empty;
        public string?      PisSchema       { get; set; } = string.Empty;
        public string?      Conn            { get; set; } = string.Empty;

        public string?      Action          { get; set; } = string.Empty;
        public bool         IsLoading       { get; set; } = true;
        public string?      ModalCaption    { get; set; } = string.Empty;
        public bool         ShowEntryModal  { get; set; } = false;
        public bool         IsEdit          { get; set; } = false;

        public string?      DateErrorMsg     { get; set; } = string.Empty;
        public string?      ApproverErrorMsg { get; set; } = string.Empty;
        public string?      LineErrorMsg     { get; set; } = string.Empty;

        public InvadjustmenthdrModel         Hdr         { get; set; } = new();
        public List<InvadjustmenthdrModel>   Hdrs        { get; set; } = new();
        public List<InvadjustmentdtlModel>   Lines       { get; set; } = new();
        public List<InvapproverModel>        Approvers   { get; set; } = new();
        public List<InvuomModel>             Uoms        { get; set; } = new();

        public string UomText(string? code, decimal? qty)
        {
            code = code?.Trim();
            if (string.IsNullOrEmpty(code)) return "";
            var u = Uoms.FirstOrDefault(x => string.Equals(x.CodeS?.Trim(), code, StringComparison.OrdinalIgnoreCase));
            if (u == null) return code;
            return Math.Abs(qty ?? 0) > 1 && !string.IsNullOrWhiteSpace(u.CodeM) ? u.CodeM!.Trim() : u.CodeS!.Trim();
        }
    }
}
