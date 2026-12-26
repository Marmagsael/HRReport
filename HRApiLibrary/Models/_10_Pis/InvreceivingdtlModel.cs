namespace HRApiLibrary.Models._10_Pis
{
    public class InvreceivingdtlModel
    {
        public int? Id { get; set; }
        public int? ReceivingHdrId { get; set; }
        public int? InvItemId { get; set; }
        public decimal? qtyRcvd { get; set; }
        public decimal? QtyReserved { get; set; }
        public decimal? QtyIssued { get; set; }
        public DateTime? Expiration { get; set; }
        public int? LocationId { get; set; }
        public decimal? up { get; set; }
        public string? status { get; set; }
        public string? SerialNo { get; set; }
        public string? LicNo { get; set; }
        public string? TagNo { get; set; }
    }
}
