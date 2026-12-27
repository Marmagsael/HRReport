using HRApiLibrary.Models._10_Pis;

namespace HRMvc.Applications.PisModules.Vars
{
    public class V2425Model
    {
        public string?      Pisdb           { get; set; } = string.Empty;
        public string?      Conn            { get; set; } = string.Empty;

        public string?      Action          { get; set; } = string.Empty;
        public bool         IsLoading       { get; set; } = true;
        public string?      ModalCaption    { get; set; } = string.Empty;
        public bool         ShowEntryModal  { get; set; } = false;
        public bool         IsEdit          { get; set; } = false;

        public string?      SupplierErrorMsg { get; set; } = string.Empty;
        public string?      DateErrorMsg     { get; set; } = string.Empty;
        public string?      LineErrorMsg     { get; set; } = string.Empty;

        public InvreceivinghdrModel         Hdr         { get; set; } = new();
        public List<InvreceivinghdrModel>   Hdrs        { get; set; } = new();
        public List<InvreceivingdtlModel>   Lines       { get; set; } = new();
        public InvreceivingdtlModel         NewLine     { get; set; } = new();

        public List<InvitemsModel>          Items       { get; set; } = new();
        public List<InvuomModel>            Uoms        { get; set; } = new();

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
