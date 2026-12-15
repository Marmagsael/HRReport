using Microsoft.JSInterop;
using Telerik.Reporting;
using Telerik.Reporting.Processing;

namespace HRMvc.StartupConfig;

// Renders a .trdp to a file and downloads it in the browser (same steps as IframeReportRenderer)
public static class ReportFileRenderer
{
    public static async Task DownloadAsync(IJSRuntime js, IWebHostEnvironment env, string relativePath,
        IEnumerable<object> data, Dictionary<string, object>? parameters, string format, string fileName)
    {
        var fullPath = Path.Combine(env.ContentRootPath, relativePath);

        Telerik.Reporting.Report report;
        using (var fs = File.OpenRead(fullPath))
            report = (Telerik.Reporting.Report)new ReportPackager().UnpackageDocument(fs);

        foreach (var p in parameters ?? [])
            if (report.ReportParameters[p.Key] != null) report.ReportParameters[p.Key].Value = p.Value;

        report.DataSource = new ObjectDataSource { DataSource = data };

        var result = new ReportProcessor().RenderReport(format, new InstanceReportSource { ReportDocument = report }, null);
        await js.InvokeVoidAsync("downloadFile", fileName, Convert.ToBase64String(result.DocumentBytes));
    }
}
