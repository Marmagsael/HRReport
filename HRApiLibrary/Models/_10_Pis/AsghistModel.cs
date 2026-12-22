namespace HRApiLibrary.Models._10_Pis
{
    public class AsghistEmployeeModel
    {
        public string EmpNumber { get; set; } = "";
        public string EmpName { get; set; } = "";
        public string Status { get; set; } = "";
        public string ClName { get; set; } = "";
    }

    public class AsghistMoveModel
    {
        public string Mode { get; set; } = "";
        public string Number { get; set; } = "";
        public DateTime? PrepDate { get; set; }
        public string ClNumber { get; set; } = "";
        public string ClName { get; set; } = "";
        public DateTime? SaDate { get; set; }
        public string Reason { get; set; } = "";
    }

    public class AsghistLeaveModel
    {
        public string ControlNo { get; set; } = "";
        public DateTime? DateFiled { get; set; }
        public string LeaveType { get; set; } = "";
        public DateTime? DateStart { get; set; }
        public DateTime? DateEnd { get; set; }
        public double? NoOfDays { get; set; }
        public string Reason { get; set; } = "";
    }
}
