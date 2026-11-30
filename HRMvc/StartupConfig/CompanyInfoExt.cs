namespace HRMvc.StartupConfig;

public static class CompanyInfoExt
{
    public static bool ShowCreateCompany(this IConfiguration config)
    {
        var v = config.GetSection("CompanyInfo:ShowCreateCompany").Value;
        return v is null ? config.GetSection("CompanyInfo:Exclusive").Value != "true" : v.Trim().Equals("true", StringComparison.OrdinalIgnoreCase);
    }
}
