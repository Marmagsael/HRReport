using HRApiLibrary.Models._10_Pis;

namespace HRMvc.Applications.PisModules.Vars
{
    public class V2402Model
    {
        public string?      Pisdb           { get; set; } = string.Empty;
        public string?      Conn            { get; set; } = string.Empty;

        public string?      Action          { get; set; } = string.Empty;
        public bool         IsLoading       { get; set; } = true;
        public string?      ModalCaption    { get; set; } = string.Empty;
        public bool         ShowEntryModal  { get; set; } = false;
        public bool         IsEdit          { get; set; } = false;

        public string?      CodeErrorMsg    { get; set; } = string.Empty;
        public string?      NameErrorMsg    { get; set; } = string.Empty;
        public string?      BarcodeErrorMsg { get; set; } = string.Empty;
        public string?      SkuErrorMsg     { get; set; } = string.Empty;

        public InvitemsModel            Item        { get; set; } = new();
        public List<InvitemsModel>      Items       { get; set; } = new();
        public List<int>                ItemTagIds  { get; set; } = new();

        public List<InvcategoryModel>   Categories  { get; set; } = new();
        public List<InvtypeModel>       Types       { get; set; } = new();
        public List<InvusageModel>      Usages      { get; set; } = new();
        public List<InvmakeModel>       Makes       { get; set; } = new();
        public List<InvmodelModel>      Models      { get; set; } = new();
        public List<InvtagsModel>       Tags        { get; set; } = new();
        public List<InvuomModel>        Uoms        { get; set; } = new();

        public string UomText(string? code, decimal? qty)
        {
            code = code?.Trim();
            if (string.IsNullOrEmpty(code)) return "";
            var u = Uoms.FirstOrDefault(x => string.Equals(x.CodeS?.Trim(), code, StringComparison.OrdinalIgnoreCase));
            if (u == null) return code;
            return (qty ?? 0) > 1 && !string.IsNullOrWhiteSpace(u.CodeM) ? u.CodeM!.Trim() : u.CodeS!.Trim();
        }
    }
}
