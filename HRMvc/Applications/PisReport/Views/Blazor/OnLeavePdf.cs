using HRApiLibrary.Modules._2213O;
using Telerik.Reporting;
using Telerik.Reporting.Drawing;

namespace HRMvc.Applications.PisReport.Views.Blazor;

public class OnLeavePdfData
{
    public byte[]? Logo;
    public string CompName = "", CompAdd = "", Period = "", LeaveType = "";
    public List<M2213_Leave> Rows = new();
}

public static class OnLeavePdf
{
    // -- letter paper, landscape; positions and widths in inches --
    static readonly (string Title, string Field, double Width, bool Right)[] Columns =
    {
        ("Emp No.",     "EmpNo",     0.55, false),
        ("Employee Name","EmpName",  1.95, false),
        ("Control No.", "ControlNo", 0.75, false),
        ("Date Filed",  "Filed",     0.72, false),
        ("Leave Type",  "LeaveType", 1.10, false),
        ("Date Start",  "Start",     0.72, false),
        ("Date End",    "End",       0.72, false),
        ("Days",        "Days",      0.48, true),
        ("With Pay",    "WithPay",   0.55, false),
        ("Reason",      "Reason",    2.78 - 0.32, false),
    };

    public static byte[] Build(OnLeavePdfData d)
    {
        var report = new Telerik.Reporting.Report();
        report.PageSettings.PaperKind = System.Drawing.Printing.PaperKind.Letter;
        report.PageSettings.Landscape = true;
        report.PageSettings.Margins = new MarginsU(Unit.Inch(0.3), Unit.Inch(0.3), Unit.Inch(0.3), Unit.Inch(0.3));
        report.DataSource = new ObjectDataSource
        {
            DataSource = d.Rows.Select(r => new
            {
                EmpNo = r.EmpNumber, r.EmpName, r.ControlNo, Filed = Day(r.DateFiled), r.LeaveType,
                Start = Day(r.DateStart), End = Day(r.DateEnd), Days = r.NoDays.ToString("0.##"), r.WithPay, r.Reason
            }).ToList()
        };

        var head = new PageHeaderSection { Height = Unit.Inch(1.35) };
        var det = new DetailSection { Height = Unit.Inch(0.18) };
        var total = new ReportFooterSection { Height = Unit.Inch(0.35) };
        var foot = new PageFooterSection { Height = Unit.Inch(0.25) };
        report.Items.Add(head);
        report.Items.Add(det);
        report.Items.Add(total);
        report.Items.Add(foot);

        Telerik.Reporting.TextBox T(ReportItemBase.ItemCollection into, string v, double top, double left, double w, double h = 0.17, double size = 8, bool bold = false, bool right = false)
        {
            var t = new Telerik.Reporting.TextBox
            {
                Value = v,
                Location = new PointU(Unit.Inch(left), Unit.Inch(top)),
                Size = new SizeU(Unit.Inch(w), Unit.Inch(h)),
                CanGrow = true
            };
            t.Style.Font.Name = "Tahoma";
            t.Style.Font.Size = Unit.Point(size);
            t.Style.Font.Bold = bold;
            t.Style.TextAlign = right ? HorizontalAlign.Right : HorizontalAlign.Left;
            t.Style.VerticalAlign = VerticalAlign.Top;
            into.Add(t);
            return t;
        }
        void L(ReportItemBase.ItemCollection into, double top)
        {
            var t = new Telerik.Reporting.TextBox
            {
                Value = "",
                Location = new PointU(Unit.Inch(0), Unit.Inch(top)),
                Size = new SizeU(Unit.Inch(10.4), Unit.Inch(0.01))
            };
            t.Style.BackgroundColor = System.Drawing.Color.Black;
            into.Add(t);
        }

        var textLeft = 0.0;
        if (d.Logo != null)
        {
            System.Drawing.Image? img = null;
            try { img = System.Drawing.Image.FromStream(new MemoryStream(d.Logo)); } catch { }
            if (img != null)
            {
                head.Items.Add(new Telerik.Reporting.PictureBox
                {
                    Value = img,
                    Sizing = ImageSizeMode.ScaleProportional,
                    Location = new PointU(Unit.Inch(0), Unit.Inch(0)),
                    Size = new SizeU(Unit.Inch(0.65), Unit.Inch(0.65))
                });
                textLeft = 0.75;
            }
        }

        T(head.Items, Literal(d.CompName), 0.05, textLeft, 7.0, 0.22, 12, true);
        T(head.Items, Literal(d.CompAdd), 0.29, textLeft, 7.0);
        T(head.Items, "On-Leave Report", 0.52, textLeft, 7.0, 0.22, 11, true);
        T(head.Items, Literal(d.Period + "   |   Leave Type: " + d.LeaveType), 0.78, textLeft, 7.0);
        T(head.Items, "Run Date: " + DateTime.Now.ToString("MM/dd/yyyy hh:mm tt"), 0.78, 7.9, 2.5, 0.17, 8, false, true);
        L(head.Items, 1.05);
        L(head.Items, 1.31);

        var left = 0.0;
        foreach (var c in Columns)
        {
            T(head.Items, c.Title, 1.1, left, c.Width - 0.05, 0.17, 8, true, c.Right);
            T(det.Items, "=Fields." + c.Field, 0.01, left, c.Width - 0.05, 0.16, 8, false, c.Right);
            left += c.Width;
        }

        L(total.Items, 0.05);
        T(total.Items, $"Total records: {d.Rows.Count}     Employees: {d.Rows.Select(r => r.EmpNumber).Distinct().Count()}", 0.12, 0, 5.0, 0.17, 8, true);

        T(foot.Items, "=\"Page \" + PageNumber + \" of \" + PageCount", 0.05, 8.4, 2.0, 0.17, 8, false, true);

        return new Telerik.Reporting.Processing.ReportProcessor()
            .RenderReport("PDF", new InstanceReportSource { ReportDocument = report }, null).DocumentBytes;
    }

    static string Day(DateTime? d) => d == null || d.Value.Year <= 1900 ? "" : d.Value.ToString("MM/dd/yyyy");

    // -- text from the database : a leading "=" must not be read as a report expression --
    static string Literal(string v) => v.StartsWith('=') ? " " + v : v;
}
