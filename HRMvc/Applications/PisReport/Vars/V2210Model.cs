using System.Globalization;

namespace HRMvc.Applications.PisReport.Vars;

public class V2210Model
{
    public string?          Msg         { get; set; } = "";
    public bool             IsLoading   { get; set; } = true;
    public string?          Action      { get; set; } = string.Empty;

    // Contracts expiring in this month
    public int              Month       { get; set; } = DateTime.Today.Month;
    public int              Year        { get; set; } = DateTime.Today.Year;

    public List<MonthItem>  Months      { get; set; } = Enumerable.Range(1, 12).Select(m => new MonthItem(m, CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(m))).ToList();
    public List<int>        Years       { get; set; } = Enumerable.Range(-1, 15).Select(i => DateTime.Today.Year - i).ToList();

    public List<R2210Model> RepDtls     { get; set; } = [];

    public record MonthItem(int Number, string Name);
}

public class R2210Model
{
    public string?   ClNumber   { get; set; } = "";
    public string?   ClName     { get; set; } = "";
    public DateTime? ContStart  { get; set; }
    public DateTime? ContEnd    { get; set; }
    public DateTime? ContExp    { get; set; }
}
