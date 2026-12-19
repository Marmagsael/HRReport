namespace HRApiLibrary.Models._10_Pis
{
    public class InvaccountabilityhdrModel
    {
        public int? Id { get; set; }
        public string? DocNo { get; set; }
        public DateTime? DocDate { get; set; }
        public string? TransType { get; set; }
        public int? DivId { get; set; }
        public int? DeptId { get; set; }
        public int? SecId { get; set; }
        public string? ClNumber { get; set; }
        public string? EmpNumber { get; set; }
        public int? LocationId { get; set; }
        public string? FromEmpNumber { get; set; }
        public string? FromClNumber { get; set; }
        public string? IssuedBy { get; set; }
        public string? ApprovedBy { get; set; }
        public string? Remarks { get; set; }
        public string? status { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
