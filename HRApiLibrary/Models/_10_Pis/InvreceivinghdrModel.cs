namespace HRApiLibrary.Models._10_Pis
{
    public class InvreceivinghdrModel
    {
        public int? Id { get; set; }
        public int? TransNo { get; set; }
        public string? PoNo { get; set; }
        public int? InvSupplierId { get; set; }
        public string? SupplierName { get; set; }
        public DateTime? DocDate { get; set; }
        public string? Status { get; set; }
        public string? DelvryType { get; set; }
        public string? PayTerms { get; set; }
        public string? DrNo { get; set; }
        public DateTime? InvDateRcvd { get; set; }
        public string? RefNo { get; set; }
        public int? UserId { get; set; }
        public DateTime? LogDate { get; set; }
        public DateTime? PostedDate { get; set; }
        public int? PostedBy { get; set; }
        public string? PostedByName { get; set; }
        public DateTime? VoidDate { get; set; }
        public int? VoidBy { get; set; }
        public string? VoidByName { get; set; }
        public int? LineCount { get; set; }
        public decimal? TotalAmount { get; set; }
    }
}
