namespace HRApiLibrary.Models._10_Pis
{
    public class InvaccountabilitydtlModel
    {
        public int? Id { get; set; }
        public int? InvAccountabilityHdrId { get; set; }
        public int? ReceivingDtlId { get; set; }
        public int? InvItemId { get; set; }
        public string? TagNo { get; set; }
        public string? SerialNo { get; set; }
        public decimal? Qty { get; set; }
        public decimal? up { get; set; }
        public string? ItemCondition { get; set; }
        public int? PrevAccountabilityDtlId { get; set; }
        public int? IsCurrentHolder { get; set; }
        public string? Remarks { get; set; }
    }
}
