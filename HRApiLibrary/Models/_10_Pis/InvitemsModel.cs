namespace HRApiLibrary.Models._10_Pis
{
    public class InvitemsModel
    {
        public int? Id { get; set; }
        public string? itemcode { get; set; }
        public string? itemname { get; set; }
        public string? barcode { get; set; }
        public string? sku { get; set; }
        public int? InvCategoryId { get; set; }
        public int? InvTypeId { get; set; }
        public int? InvUsageId { get; set; }
        public int? InvMakeId { get; set; }
        public int? InvModelId { get; set; }
        public string? uom { get; set; }
        public decimal? ReorderLvl { get; set; }
        public int? lifespan { get; set; }
        public decimal? stock { get; set; }
        public decimal? minStock { get; set; }
        public int? MonitorInv { get; set; }
    }
}
