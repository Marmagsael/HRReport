namespace HRApiLibrary.Models._10_Pis
{
    public class InvreturnModel
    {
        public int? Id { get; set; }
        public int? IssuanceDtlId { get; set; }
        public DateTime? DocDate { get; set; }
        public decimal? Qty { get; set; }
        public string? ItemCondition { get; set; }
        public string? Remarks { get; set; }
        public string? Status { get; set; }
        public int? UserId { get; set; }
        public DateTime? LogDate { get; set; }

        public int? InvItemId { get; set; }
        public string? SerialNo { get; set; }
        public string? TagNo { get; set; }
        public string? ByName { get; set; }
    }
}
