namespace HRMvc.Applications.PisModules.Vars
{
    public class V2403Model
    {
        public string?  Action              { get; set; } = string.Empty;
        public bool     IsLoading           { get; set; } = false;
        public string?  ModalCaption        { get; set; } = string.Empty;
        public bool?    IsNewEntry          { get; set; } = false;
        public bool?    ShowEntryModal      { get; set; } = false;

        // the record in the Add Equipment form
        public E2403Row         Entry       { get; set; } = new();
        public List<E2403Row>   Equipments  { get; set; } = new();

        public string?       SrchType   { get; set; }

        // dropdown lists : N/A on top, then the equipment settings tables
        public List<E2403Lookup>  Categories { get; set; } = new();
        public List<E2403Lookup>  Types      { get; set; } = new();
        public List<E2403Lookup>  Kinds      { get; set; } = new();
        public List<E2403Lookup>  Makes      { get; set; } = new();
        public List<E2403Lookup>  Models     { get; set; } = new();
        public List<E2403Lookup>  Conditions { get; set; } = new();
        public List<E2403Lookup>  Statuses   { get; set; } = new();
    }

    public class E2403Lookup
    {
        public string?  Code    { get; set; }
        public string?  Name    { get; set; }
    }

    // an equipment record; also the report row (=Fields.Logo)
    public class E2403Row
    {
        public string?  EquipCode   { get; set; }
        public string?  Description { get; set; }
        public string?  Category    { get; set; }
        public string?  Type        { get; set; }
        public string?  Kind        { get; set; }
        public string?  Make        { get; set; }
        public string?  Model       { get; set; }
        public string?  Condition   { get; set; }
        public string?  Status      { get; set; }
        public string?  OtherCap1   { get; set; }
        public string?  OtherVal1   { get; set; }
        public string?  OtherCap2   { get; set; }
        public string?  OtherVal2   { get; set; }
        public string?  Remarks     { get; set; }
        public byte[]?  Logo        { get; set; }
    }
}
