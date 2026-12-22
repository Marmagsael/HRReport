namespace HRApiLibrary.Models._10_Pis
{
    public class InvissuancedtlModel
    {
        public int? Id { get; set; }
        public int? IssuanceHdrId { get; set; }
        public int? InvItemId { get; set; }
        public int? ReceivingDtlId { get; set; }
        public int? RequestDtlId { get; set; }
        public decimal? Qty { get; set; }
        public decimal? up { get; set; }
        public string? SerialNo { get; set; }
        public string? TagNo { get; set; }
        public decimal? QtyReturned { get; set; }

        public int? RcvTransNo { get; set; }
    }

    public class InvissuancelotModel
    {
        public int? Id { get; set; }
        public int? RcvTransNo { get; set; }
        public DateTime? DocDate { get; set; }
        public string? SerialNo { get; set; }
        public string? TagNo { get; set; }
        public decimal? Available { get; set; }
        public decimal? up { get; set; }

        public string Label => $"{(RcvTransNo == null ? "Adjustment" : "Receiving #" + RcvTransNo)}  |  Avail {Available:N2}"
            + (string.IsNullOrWhiteSpace(SerialNo) ? "" : $"  |  SN {SerialNo!.Trim()}")
            + (string.IsNullOrWhiteSpace(TagNo) ? "" : $"  |  Tag {TagNo!.Trim()}");
    }

    public class InvlookupModel
    {
        public string? Code { get; set; }
        public string? Name { get; set; }
    }
}
