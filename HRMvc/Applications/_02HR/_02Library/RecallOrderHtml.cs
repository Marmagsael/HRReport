using System.Net;
using HRApiLibrary.Models._00_Main;
using HRApiLibrary.Models._10_Pis;

namespace HRMvc.Applications._02HR._02Library;

public static class RecallOrderHtml
{
    public static (string Title, string Html) Build(bool group, string trn, DateTime? trnDate, DateTime? reportOn, string reason, string statusName, List<TranrecallModel> rows, UserClaimsModel? uc, string? address = null, string? contact = null)
    {
        string caption = uc?.CoTypeCode == "SEC" ? "Client" : "Deployment";
        string title   = group ? "GROUP RECALL ORDER" : "RECALL ORDER";
        var first      = rows.FirstOrDefault();

        const string serif = "font-family:Georgia,'Times New Roman',serif;color:#1a1a1a;";
        var sb = new System.Text.StringBuilder();
        sb.Append($"<div style=\"{serif}font-size:13px;line-height:1.5;padding:8px 24px;max-width:760px;margin:0 auto\">");

        sb.Append("<div style='text-align:center;padding-bottom:12px'>");
        sb.Append($"<div style='font-size:24px;font-weight:bold;letter-spacing:2px;text-transform:uppercase'>{E(uc?.CoName)}</div>");
        if (!string.IsNullOrWhiteSpace(address)) sb.Append($"<div style='font-size:12px;color:#444;margin-top:4px'>{E(address)}</div>");
        if (!string.IsNullOrWhiteSpace(contact)) sb.Append($"<div style='font-size:12px;color:#444'>{E(contact)}</div>");
        sb.Append("</div>");
        sb.Append($"<div style='text-align:center;margin:20px 0 16px'><span style='font-size:16px;font-weight:bold;letter-spacing:4px;border-bottom:1px solid #1a1a1a;padding-bottom:3px'>{E(title)}</span></div>");

        sb.Append("<table style='width:100%;border-collapse:collapse;margin-bottom:14px'>");
        sb.Append(Head("Reference No.", trn)).Append(Head("Date", D(trnDate)));
        sb.Append(Head("To", group ? "Concerned employees (see list below)" : $"{first?.Fullname?.Trim()} ({first?.EmpNumber})"));
        sb.Append(Head("Subject", group ? "Group recall" : "Recall"));
        sb.Append("</table>");

        string from = group ? "their present assignments" : $"your present assignment at <b>{E(first?.DeploymentName)}</b>";
        sb.Append($"<p style='text-align:justify;margin:0 0 12px'>Please be advised that {(group ? "the employees listed below are" : "you are")} hereby <b>recalled</b> from {from}, and {(group ? "are" : "you are")} required to report on <b>{E(D(reportOn))}</b>.</p>");

        if (group)
        {
            sb.Append("<table style='width:100%;border-collapse:collapse;margin-bottom:14px;font-size:12px'>");
            sb.Append($"<tr><th style='text-align:left;padding:4px 8px;border-bottom:1px solid #1a1a1a;width:90px'>Emp. No.</th><th style='text-align:left;padding:4px 8px;border-bottom:1px solid #1a1a1a'>Name</th><th style='text-align:left;padding:4px 8px;border-bottom:1px solid #1a1a1a'>{caption}</th></tr>");
            foreach (var r in rows)
                sb.Append($"<tr><td style='padding:3px 8px'>{E(r.EmpNumber)}</td><td style='padding:3px 8px'>{E(r.Fullname?.Trim())}</td><td style='padding:3px 8px'>{E(r.DeploymentName)}</td></tr>");
            sb.Append("</table>");
        }

        sb.Append("<table style='width:100%;border-collapse:collapse;margin-bottom:14px'>");
        if (!group) sb.Append(Row(caption, first?.DeploymentName ?? string.Empty));
        sb.Append(Row("Report On", D(reportOn))).Append(Row("Reason / Instruction", reason)).Append(Row("Status", statusName));
        sb.Append("</table>");

        sb.Append("<p style='text-align:justify;margin:0'>This order takes effect on the date stated above and remains in force unless sooner revoked or amended.</p>");

        sb.Append("<table style='width:100%;margin-top:48px;border-collapse:collapse'><tr>");
        sb.Append(Sign("Prepared by", string.Empty)).Append(Sign("Approved by", string.Empty)).Append(Sign("Received by", group ? string.Empty : first?.Fullname?.Trim() ?? string.Empty));
        sb.Append("</tr></table>");

        sb.Append($"<div style='margin-top:28px;padding-top:6px;border-top:1px solid #bbb;font-size:10.5px;color:#777;display:flex;justify-content:space-between'><span>{E(trn)}</span><span>Printed {DateTime.Now:MMMM dd, yyyy}</span></div>");
        sb.Append("</div>");

        return (title, sb.ToString());
    }

    static string E(string? s) => WebUtility.HtmlEncode(s ?? string.Empty);
    static string D(DateTime? d) => d.HasValue && d.Value.Year > 1 ? d.Value.ToString("MMMM dd, yyyy") : string.Empty;
    static string Row(string label, string value) =>
        $"<tr><td style='padding:5px 10px;width:200px;color:#555;vertical-align:top'>{E(label)}</td><td style='padding:5px 10px;font-weight:bold'>{E(value)}</td></tr>";
    static string Head(string label, string? value) =>
        $"<tr><td style='padding:3px 0;width:130px;font-weight:bold;vertical-align:top'>{E(label)}:</td><td style='padding:3px 0'>{E(value)}</td></tr>";
    static string Sign(string label, string name) =>
        $"<td style='width:33%;text-align:center;vertical-align:bottom;padding:0 16px'><div style='min-height:22px;font-weight:bold'>{E(name)}</div><div style='border-top:1px solid #1a1a1a;padding-top:4px;font-size:12px;color:#444'>{E(label)}</div></td>";
}
