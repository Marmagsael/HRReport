namespace HRApiLibrary.Models._10_Pis;

public class AttPeriodModel
{
    public string?   PYear    { get; set; }
    public string?   PMonth   { get; set; }
    public string?   Prd      { get; set; }
    public DateTime? AttStart { get; set; }
    public DateTime? AttEnd   { get; set; }
    public string?   Status   { get; set; }

    public string TrnPrefix => string.IsNullOrWhiteSpace(PYear) || PYear.Trim().Length < 4 ? string.Empty
                             : $"{PYear.Trim()[2..]}{(PMonth ?? "").Trim().PadLeft(2, '0')}{(Prd ?? "").Trim().PadLeft(2, '0')}-";
}

public class AttPeriodGroupRow
{
    public int     Id          { get; set; }
    public string? Code        { get; set; }
    public string? Name        { get; set; }
    public string? Trn         { get; set; }
    public string? GroupStatus { get; set; }
    public string  AmsStatus   { get; set; } = "N";
    public string  PayStatus   { get; set; } = "N";

    public bool AllLocked => AmsStatus == "L" && PayStatus == "L";
}
