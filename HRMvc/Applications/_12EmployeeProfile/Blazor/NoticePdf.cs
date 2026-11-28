using Telerik.Reporting;
using Telerik.Reporting.Drawing;

namespace HRMvc.Applications._12EmployeeProfile.Blazor;

public class NoticePdfData
{
    public byte[]? Logo;
    public string CompName = "", CompAdd = "", ControlNo = "", To = "", From = "", Cc = "", Date = "", Subject = "", Message = "";
    public string Sign1 = "", Pos1 = "", Sign2 = "", Pos2 = "";
}

public static class NoticePdf
{
    // -- The letter of the FoxPro notice.frx : letter paper, positions in inches --
    public static byte[] Build(NoticePdfData d)
    {
        var report = new Telerik.Reporting.Report();
        report.PageSettings.PaperKind = System.Drawing.Printing.PaperKind.Letter;
        report.PageSettings.Margins = new MarginsU(Unit.Inch(0), Unit.Inch(0), Unit.Inch(0), Unit.Inch(0));
        var det = new DetailSection { Height = Unit.Inch(7.7) };
        report.Items.Add(det);

        void T(string v, double top, double left, double w, double h = 0.19, double size = 10, bool bold = false, bool italic = false, string font = "Tahoma")
        {
            var t = new Telerik.Reporting.TextBox
            {
                Value = Literal(v),
                Location = new PointU(Unit.Inch(left), Unit.Inch(top)),
                Size = new SizeU(Unit.Inch(w), Unit.Inch(h)),
                CanGrow = true
            };
            t.Style.Font.Name = font;
            t.Style.Font.Size = Unit.Point(size);
            t.Style.Font.Bold = bold;
            t.Style.Font.Italic = italic;
            t.Style.VerticalAlign = VerticalAlign.Top;
            det.Items.Add(t);
        }
        void L(double top, double left, double w, double thick = 0.01)
        {
            var t = new Telerik.Reporting.TextBox
            {
                Value = "",
                Location = new PointU(Unit.Inch(left), Unit.Inch(top)),
                Size = new SizeU(Unit.Inch(w), Unit.Inch(thick))
            };
            t.Style.BackgroundColor = System.Drawing.Color.Black;
            det.Items.Add(t);
        }

        if (d.Logo != null)
        {
            System.Drawing.Image? img = null;
            try { img = System.Drawing.Image.FromStream(new MemoryStream(d.Logo)); } catch { }
            if (img != null)
                det.Items.Add(new Telerik.Reporting.PictureBox
                {
                    Value = img,
                    Sizing = ImageSizeMode.ScaleProportional,
                    Location = new PointU(Unit.Inch(0.698), Unit.Inch(0.635)),
                    Size = new SizeU(Unit.Inch(0.76), Unit.Inch(0.75))
                });
        }

        T(d.CompName, 0.802, 1.5, 5.49, 0.22, 13, true, false, "Arial");
        T(d.CompAdd, 0.99, 1.5, 5.49, 0.18, 9, false, false, "Arial");

        T("Control No.", 1.708, 6.1, 0.9);
        T(d.ControlNo, 1.708, 7.031, 0.97);

        L(1.969, 0.49, 7.51); L(2.01, 0.49, 7.51, 0.021);
        foreach (var (label, value, top) in new[] { ("To", d.To, 2.094), ("From", d.From, 2.292), ("Cc", d.Cc, 2.49), ("Date", d.Date, 2.688) })
        {
            T(label, top, 0.49, 0.5);
            T(":", top, 1.01, 0.08);
            T(value, top, 1.115, 6.8);
        }
        T("Subject", 2.885, 0.49, 0.52);
        T(":", 2.885, 1.01, 0.08);
        T("NOTICE TO REPORT TO THE OFFICE - " + d.Subject, 2.885, 1.115, 6.8, 0.19, 10, true);
        L(3.208, 0.49, 7.51); L(3.25, 0.49, 7.51, 0.021);

        T(d.Message, 3.375, 0.49, 6.93, 0.854, 10, false, false, "Arial");
        T("For your information and compliance.", 4.312, 0.469, 4.0, 0.19, 10, false, false, "Arial");
        T("Very truly yours,", 4.781, 0.469, 2.0, 0.19, 10, false, false, "Arial");
        T(d.Sign1, 5.396, 0.469, 3.2, 0.19, 10, true);
        T(d.Pos1, 5.604, 0.469, 3.2);

        T("Approved by:", 5.927, 5.458, 2.0, 0.19, 10, false, false, "Arial");
        T(d.Sign2, 6.5, 5.458, 2.5, 0.19, 10, true);
        T(d.Pos2, 6.719, 5.458, 2.5, 0.17, 8, false, true);

        T("Received by:", 7.292, 0.469, 0.82, 0.19, 10, false, false, "Arial");
        L(7.438, 1.281, 2.396);

        return new Telerik.Reporting.Processing.ReportProcessor()
            .RenderReport("PDF", new InstanceReportSource { ReportDocument = report }, null).DocumentBytes;
    }

    // -- text typed by the user : a leading "=" must not be read as a report expression --
    static string Literal(string v) => v.StartsWith('=') ? " " + v : v;
}
