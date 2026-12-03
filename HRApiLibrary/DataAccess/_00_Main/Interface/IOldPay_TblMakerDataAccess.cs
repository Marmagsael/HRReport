namespace HRApiLibrary.DataAccess._00_Main.Interface
{
    public interface IOldPay_TblMakerDataAccess
    {
        Task _01OldPayTable(string? schema, string? connName = "MySqlConn");
        Task _01OldPayMasterDefaults(string? schema, string? connName = "MySqlConn");
        Task _01OldPayDefaults(string? schema, string? pisSchema, string? connName = "MySqlConn");
        Task _01ReportSettings(string? schema, string? conn);
        Task _01PayrollprdStatus(string? schema, string? conn);
    Task _01PayrollgrpClient(string? schema, string? conn);
    }
}
