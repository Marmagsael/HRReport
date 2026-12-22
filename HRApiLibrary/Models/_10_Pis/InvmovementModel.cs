namespace HRApiLibrary.Models._10_Pis
{
    public class InvmovementModel
    {
        public int Id { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string? Category { get; set; }
        public string? Type { get; set; }
        public string? Uom { get; set; }
        public decimal Beginning { get; set; }
        public decimal Received { get; set; }
        public decimal Returned { get; set; }
        public decimal AdjIn { get; set; }
        public decimal Issued { get; set; }
        public decimal AdjOut { get; set; }
        public decimal OnHand { get; set; }
        public string Label => $"{ItemCode} - {ItemName}";
        public decimal Ending => Beginning + Received + Returned + AdjIn - Issued - AdjOut;
    }

    public class InvmoverowModel
    {
        public DateTime? Date { get; set; }
        public string? DocType { get; set; }
        public int? RefNo { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string? Uom { get; set; }
        public string? Party { get; set; }
        public decimal In { get; set; }
        public decimal Out { get; set; }
        public decimal? Balance { get; set; }
    }

    public class InvcardModel
    {
        public DateTime? Date { get; set; }
        public string? DocType { get; set; }
        public int? RefNo { get; set; }
        public string? Party { get; set; }
        public decimal In { get; set; }
        public decimal Out { get; set; }
        public decimal Balance { get; set; }
    }

    public class InvonhandModel
    {
        public int Id { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string? Category { get; set; }
        public string? Type { get; set; }
        public string? Uom { get; set; }
        public decimal OnHand { get; set; }
        public decimal ReorderLvl { get; set; }
        public decimal MinStock { get; set; }
        public decimal Value { get; set; }
        public string Status => OnHand <= 0 ? "Out of Stock" : ReorderLvl > 0 && OnHand <= ReorderLvl ? "Reorder" : "OK";
    }

    public class InvaccountrepModel
    {
        public DateTime? DocDate { get; set; }
        public int? TransNo { get; set; }
        public string? EmpNumber { get; set; }
        public string? Holder { get; set; }
        public string? ClNumber { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string? Uom { get; set; }
        public string? SerialNo { get; set; }
        public string? TagNo { get; set; }
        public decimal Qty { get; set; }
        public decimal Returned { get; set; }
        public decimal Outstanding => Qty - Returned;
    }
}
