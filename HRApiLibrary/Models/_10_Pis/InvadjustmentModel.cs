namespace HRApiLibrary.Models._10_Pis
{
    public class InvadjustmenthdrModel
    {
        public int? Id { get; set; }
        public int? TransNo { get; set; }
        public DateTime? DocDate { get; set; }
        public string? Reason { get; set; }
        public string? CountType { get; set; }
        public string? Remarks { get; set; }
        public string? Status { get; set; }
        public int? ApproverId { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? LogDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public int? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? RejectReason { get; set; }
        public DateTime? PostedDate { get; set; }
        public int? PostedBy { get; set; }

        public string? CreatedByName { get; set; }
        public string? ApprovedByName { get; set; }
        public string? ApproverName { get; set; }
        public decimal? NetQty { get; set; }
    }

    public class InvadjustmentdtlModel
    {
        public int? Id { get; set; }
        public int? AdjustmentHdrId { get; set; }
        public int? InvItemId { get; set; }
        public decimal? Qty { get; set; }
        public decimal? QtyBefore { get; set; }
        public int? ReceivingDtlId { get; set; }
        public decimal? up { get; set; }
        public string? SerialNo { get; set; }
        public string? TagNo { get; set; }

        public string? ItemName { get; set; }
        public string? ItemUom { get; set; }
        public int? RcvTransNo { get; set; }
    }

    public static class InvAdjustmentReasons
    {
        public const string PhysicalCount = "Physical Count";
        public const string DamagedLost = "Damaged / Lost";
        public const string Correction = "Correction";
        public const string Blind = "Blind";
        public const string NonBlind = "Non-blind";
        public static readonly string[] CountTypes = { NonBlind, Blind };
        public static readonly string[] All = { PhysicalCount, DamagedLost, Correction };
    }
}
