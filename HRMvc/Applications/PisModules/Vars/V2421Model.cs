using HRApiLibrary.Models._10_Pis.OPis;

namespace HRMvc.Applications.PisModules.Vars
{
    public class V2421Model
    {
        public string?      OPisdb          { get; set; } = string.Empty;
        public string?      Conn            { get; set; } = string.Empty;

        public string?      Action          { get; set; } = string.Empty;
        public bool         IsLoading       { get; set; } = true;
        public bool?        UcLoaded        { get; set; } = false;

        public string?      ModalCaption    { get; set; } = string.Empty;
        public bool         ShowEntryModal  { get; set; } = false;
        public bool         IsEdit          { get; set; } = false;

        public string?      CodeErrorMsg        { get; set; } = string.Empty;
        public string?      DescriptionErrorMsg { get; set; } = string.Empty;

        public OEquipmentConditionModel          Entry   { get; set; } = new();
        public List<OEquipmentConditionModel>    Items   { get; set; } = new();
    }
}
