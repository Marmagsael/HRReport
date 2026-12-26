namespace HRApiLibrary.Models._10_Pis
{
    public class InvrequesthdrModel
    {
        public int? Id { get; set; }
        public int? TransNo { get; set; }
        public DateTime? DocDate { get; set; }
        public string? ClNumber { get; set; }
        public int? DivId { get; set; }
        public int? DeptId { get; set; }
        public int? SecId { get; set; }
        public string? EmpNumber { get; set; }
        public string? Remarks { get; set; }
        public string? Status { get; set; }
        public int? RequestedBy { get; set; }
        public DateTime? LogDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public int? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? RejectReason { get; set; }
        public int? ApproverId { get; set; }
        public string? RequestedEmpNumber { get; set; }
        public string? ApproverName { get; set; }

        public string? ClName { get; set; }
        public string? DivName { get; set; }
        public string? DeptName { get; set; }
        public string? SecName { get; set; }
        public string? EmpName { get; set; }
        public string? RequestedByName { get; set; }
        public string? ApprovedByName { get; set; }

        public string IssuedTo => string.Join(" / ", new[] { ClName?.Trim(), DivName?.Trim(), DeptName?.Trim(), SecName?.Trim(), EmpName?.Trim() }.Where(x => !string.IsNullOrWhiteSpace(x)));
        public string Label => $"Request #{TransNo}  |  {IssuedTo}";
    }

    public class InvrequestdtlModel
    {
        public int? Id { get; set; }
        public int? RequestHdrId { get; set; }
        public int? InvItemId { get; set; }
        public decimal? Qty { get; set; }
        public decimal? QtyIssued { get; set; }
        public decimal? QtyPending { get; set; }
        public decimal? Outstanding { get; set; }
        public string? ItemName { get; set; }
        public string? ItemUom { get; set; }

        public string Label => $"{ItemName?.Trim()}  |  Outstanding {Outstanding:N2}";
    }

    public class InvapproverModel
    {
        public int? Id { get; set; }
        public string? EmpNumber { get; set; }
        public bool? Active { get; set; }
        public int? UserId { get; set; }
        public DateTime? LogDate { get; set; }
        public string? EmpName { get; set; }
    }
}
