namespace HRApiLibrary.Models._10_Pis
{
    public class InvissuancehdrModel
    {
        public int? Id { get; set; }
        public int? TransNo { get; set; }
        public int? RequestHdrId { get; set; }
        public DateTime? DocDate { get; set; }
        public string? ClNumber { get; set; }
        public int? DivId { get; set; }
        public int? DeptId { get; set; }
        public int? SecId { get; set; }
        public string? EmpNumber { get; set; }
        public string? Remarks { get; set; }
        public string? Status { get; set; }
        public int? UserId { get; set; }
        public DateTime? LogDate { get; set; }
        public DateTime? PostedDate { get; set; }
        public int? PostedBy { get; set; }
        public DateTime? VoidDate { get; set; }
        public int? VoidBy { get; set; }
        public string? DocType { get; set; }
        public decimal? QtyOut { get; set; }

        public int? RequestTransNo { get; set; }
        public string? ClName { get; set; }
        public string? DivName { get; set; }
        public string? DeptName { get; set; }
        public string? SecName { get; set; }
        public string? EmpName { get; set; }
        public string? PostedByName { get; set; }
        public string? VoidByName { get; set; }
    }
}
