using System.Net;
using HRApiLibrary.Models._00_Main;

namespace HRMvc.Applications._02HR._02Library;

public static class DeploymentOrderHtml
{
    public static (string Title, string Html) Build(V242 v, UserClaimsModel? uc)
    {
        var t = v.TrandepApproval;

        string caption = uc?.CoTypeCode == "SEC" ? "Client" : "Deployment";
        string title   = v.IsChange ? "CHANGE OF " + caption.ToUpper() + " ORDER" : caption.ToUpper() + " ORDER";

        string empType   = Name(t.IdEmploymentType, v.Employtypes?.Select(x => (x!.Id, x.Name)));
        string division  = Name(t.IdDivision,       v.Divs?.Select(x => (x!.Id, x.Name)));
        string dept      = Name(t.IdDepartment,     v.Depts?.Select(x => (x!.Id, x.Name)));
        string section   = Name(t.IdSection,        v.SecList?.Select(x => (x!.Id, x.Name)));
        string deploy    = Name(t.IdDeployment,     v.Deployments?.Select(x => (x!.Id, x.Name)));
        string position  = Name(t.IdPosition,       v.Positions?.Select(x => (x!.Id, x.Name)));
        string designate = Name(t.IdDesignation,    v.Designations?.Select(x => (x!.Id, x.Name)));

        string approver = v.RDepApproverDeps?.FirstOrDefault(x => x?.Systemid == t.IdApprover)?.Fullname?.Trim() ?? string.Empty;
        bool hasEnd     = t.DepEnd.HasValue && t.DepEnd.Value.Year > 1;
        string period   = hasEnd ? $"effective {D(t.DepStart)} until {D(t.DepEnd)}" : $"effective {D(t.DepStart)} until further notice";
        string verb     = v.IsChange ? "reassigned" : "deployed";

        const string serif = "font-family:Georgia,'Times New Roman',serif;color:#1a1a1a;";
        var sb = new System.Text.StringBuilder();
        sb.Append($"<div style=\"{serif}font-size:13px;line-height:1.5;padding:8px 24px;max-width:760px;margin:0 auto;page-break-inside:avoid\">");

        sb.Append("<div style='text-align:center;padding-bottom:12px;border-bottom:3px double #1a1a1a'>");
        sb.Append($"<div style='font-size:24px;font-weight:bold;letter-spacing:2px;text-transform:uppercase'>{E(uc?.CoName)}</div></div>");

        sb.Append($"<div style='text-align:center;margin:20px 0 16px'><span style='font-size:16px;font-weight:bold;letter-spacing:4px;border-bottom:1px solid #1a1a1a;padding-bottom:3px'>{E(title)}</span></div>");

        sb.Append("<table style='width:100%;border-collapse:collapse;margin-bottom:14px'>");
        sb.Append(Head("Reference No.", t.TranNumber)).Append(Head("Date", D(t.PrepDate)));
        sb.Append(Head("To", v.Empmas?.Fullname + " (" + (v.Empmas?.EmpNumber ?? v.Empnumber) + ")"));
        sb.Append(Head("Subject", title.Substring(0, 1) + title.Substring(1).ToLower()));
        sb.Append("</table>");

        sb.Append($"<p style='text-align:justify;margin:0 0 12px'>Please be advised that you are hereby <b>{verb}</b> to <b>{E(deploy)}</b>, {E(period)}, under the following assignment:</p>");

        sb.Append("<table style='width:100%;border-collapse:collapse;margin-bottom:14px'>");
        sb.Append(Row(caption, deploy)).Append(Row("Designation", designate)).Append(Row("Position", position)).Append(Row("Employment Type", empType));
        sb.Append(Row("Division", division)).Append(Row("Department", dept)).Append(Row("Section", section));
        sb.Append(Row("Effective Date", D(t.DepStart))).Append(Row("End Date", hasEnd ? D(t.DepEnd) : "Until further notice"));
        sb.Append("</table>");

        sb.Append("<p style='text-align:justify;margin:0'>You are expected to report accordingly and to observe the policies and regulations applicable to your assignment. This order takes effect on the date stated above and remains in force unless sooner revoked or amended.</p>");

        sb.Append("<table style='width:100%;margin-top:48px;border-collapse:collapse'><tr>");
        sb.Append(Sign("Prepared by", string.Empty)).Append(Sign("Approved by", approver)).Append(Sign("Received by", v.Empmas?.Fullname ?? string.Empty));
        sb.Append("</tr></table>");

        sb.Append($"<div style='margin-top:28px;padding-top:6px;border-top:1px solid #bbb;font-size:10.5px;color:#777;display:flex;justify-content:space-between'><span>{E(t.TranNumber)}</span><span>Printed {DateTime.Now:MMMM dd, yyyy}</span></div>");
        sb.Append("</div>");

        return (title, sb.ToString());
    }

    static string E(string? s) => WebUtility.HtmlEncode(s ?? string.Empty);
    static string D(DateTime? d) => d.HasValue && d.Value.Year > 1 ? d.Value.ToString("MMMM dd, yyyy") : string.Empty;
    static string Name(int? id, IEnumerable<(int? Id, string? Name)>? list) => list?.FirstOrDefault(x => x.Id == id).Name?.Trim() ?? string.Empty;
    static string Row(string label, string value) =>
        $"<tr><td style='padding:5px 10px;width:200px;color:#555;border-bottom:1px solid #d4d4d4'>{E(label)}</td><td style='padding:5px 10px;font-weight:bold;border-bottom:1px solid #d4d4d4'>{E(value)}</td></tr>";

    static string Head(string label, string? value) =>
        $"<tr><td style='padding:3px 0;width:130px;font-weight:bold;vertical-align:top'>{E(label)}:</td><td style='padding:3px 0'>{E(value)}</td></tr>";

    static string Sign(string label, string name) =>
        $"<td style='width:33%;text-align:center;vertical-align:bottom;padding:0 16px'><div style='min-height:22px;font-weight:bold'>{E(name)}</div><div style='border-top:1px solid #1a1a1a;padding-top:4px;font-size:12px;color:#444'>{E(label)}</div></td>";
}
