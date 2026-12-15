using HRApiLibrary.Models._10_Pis;

namespace HRMvc.Applications.PisModules.Vars
{
    public class V2421Model
    {
        public string?      Pisdb          { get; set; } = string.Empty;
        public string?      Conn            { get; set; } = string.Empty;

        public string?      Action          { get; set; } = string.Empty;
        public bool         IsLoading       { get; set; } = true;
        public bool?        UcLoaded        { get; set; } = false;

        public string?      ModalCaption    { get; set; } = string.Empty;
        public bool         ShowEntryModal  { get; set; } = false;
        public bool         IsEdit          { get; set; } = false;

        public string?      CodeErrorMsg        { get; set; } = string.Empty;
        public string?      DescriptionErrorMsg { get; set; } = string.Empty;

        public EquipconditionModel          EquipCondition  { get; set; } = new();
        public List<EquipconditionModel>    EquipConditions { get; set; } = new();
    }
}
