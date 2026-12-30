using HRApiLibrary.DataAccess._00_Main.Interface;
using HRApiLibrary.DataAccess._11_AMS;
using HRApiLibrary.DataAccess._20_Pay.Interface;
using HRApiLibrary.DataAccess._90_Utils.Interface;

namespace HRMvc.StartupConfig;

// -- DB update : appsettings "Migrations": "true" runs the table makers, "false" runs nothing ----------------
// -- 1). startup : main + MainPis masterfiles
// -- 2). after login / switch company : the current company's schemas only (PIS, AMS, Pay, Acctg, old PIS, old Pay)
// -- The makers only add what is missing (CREATE IF NOT EXISTS, ALTER if missing, seed if empty) -------------
// -- A new company always gets its tables + initial data in L01CompanySetup.CreateSchemas (not tied to this switch)
public static class MigrationExt
{
    private const string LockName = "hrseries_table_makers";

    private class CompanySchemas
    {
        public string?  PISSchema   { get; set; }
        public string?  AMSSchema   { get; set; }
        public string?  PaySchema   { get; set; }
        public string?  AcctgSchema { get; set; }
        public string?  OldPis      { get; set; }
        public string?  OldPay      { get; set; }
        public int?     CountryId   { get; set; }
    }

    public static bool On(IConfiguration config) => config.GetValue<string>("Migrations") == "true";

    // -- Startup : main + MainPis; a failure stops the app, so it never runs on a half updated database --
    public static async Task RunMigrations(this WebApplication app)
    {
        var config  = app.Configuration;
        var log     = app.Logger;

        if (!On(config))
        {
            log.LogInformation("Migrations : off (appsettings Migrations is not true)");
            return;
        }

        string main     = config.GetSection("Schema:Main").Value    ?? "Main";
        string mainPis  = config.GetSection("Schema:MainPis").Value ?? "MainPis";
        string conn     = config.GetSection("Schema:DefConn").Value ?? "MySqlConn";

        using var scope = app.Services.CreateScope();
        var sp          = scope.ServiceProvider;
        var sql         = sp.GetRequiredService<I_90_001_MySqlDataAccess>();

        // -- One app instance at a time : the lock lives on this connection --
        using var lockCn = sql.GetConnString(conn);
        lockCn.Open();

        try
        {
            if (Convert.ToInt32(Scalar(lockCn, $"SELECT GET_LOCK('{LockName}', 900)")) != 1)
                throw new InvalidOperationException("Migrations : could not get the lock (another instance is running them).");

            try
            {
                var started = DateTime.Now;

                log.LogInformation("Migrations : main");
                await sp.GetRequiredService<I_00MainTblMakerAccess>()._01MainTable(main, conn);

                log.LogInformation("Migrations : {Schema} masterfiles", mainPis);
                await sp.GetRequiredService<I_00MainPisMasterfileMaker>()._01MainPisMasterfile(mainPis, conn);

                await CharsetLatin1(sp, log, conn, main, mainPis, "MainPay");

                log.LogInformation("Migrations : done in {Seconds:0} s", (DateTime.Now - started).TotalSeconds);
            }
            finally
            {
                Scalar(lockCn, $"SELECT RELEASE_LOCK('{LockName}')");
            }
        }
        catch (Exception ex)
        {
            log.LogCritical(ex, "Migrations : failed, the app is stopped. Fix the database or set Migrations to false, then start the app again.");
            throw;
        }
    }

    // -- After login / switch company : the current company only; a failure is logged and the login goes on --
    public static async Task RunCompany(IServiceProvider sp, int? companyId)
    {
        var config = sp.GetRequiredService<IConfiguration>();
        if (!On(config) || companyId is null or <= 0) return;

        var log         = sp.GetRequiredService<ILoggerFactory>().CreateLogger("Migrations");
        string main     = config.GetSection("Schema:Main").Value    ?? "Main";
        string mainPis  = config.GetSection("Schema:MainPis").Value ?? "MainPis";
        string conn     = config.GetSection("Schema:DefConn").Value ?? "MySqlConn";
        string lockName = $"{LockName}_{companyId}";
        var sql         = sp.GetRequiredService<I_90_001_MySqlDataAccess>();

        try
        {
            // -- One run per company at a time (two users of the same company logging in together) --
            using var lockCn = sql.GetConnString(conn);
            lockCn.Open();

            if (Convert.ToInt32(Scalar(lockCn, $"SELECT GET_LOCK('{lockName}', 900)")) != 1)
                throw new InvalidOperationException($"Migrations : could not get the lock for company {companyId}.");

            try
            {
                var started = DateTime.Now;
                await RunCompanySteps(sp, sql, log, config, main, mainPis, conn, companyId.Value);
                log.LogInformation("Migrations : company {CompanyId} done in {Seconds:0} s", companyId, (DateTime.Now - started).TotalSeconds);
            }
            finally
            {
                Scalar(lockCn, $"SELECT RELEASE_LOCK('{lockName}')");
            }
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Migrations : company {CompanyId} failed, the login goes on.", companyId);
        }
    }

    // -- After login / switch company : the current company first, then every other company the user owns --
    public static async Task RunOwnedCompanies(IServiceProvider sp, int userId, int? currentCompanyId)
    {
        var config = sp.GetRequiredService<IConfiguration>();
        if (!On(config)) return;

        var ids = new List<int>();
        if (currentCompanyId is > 0) ids.Add(currentCompanyId.Value);

        try
        {
            string main = config.GetSection("Schema:Main").Value ?? "Main";
            string conn = config.GetSection("Schema:DefConn").Value ?? "MySqlConn";
            var sql     = sp.GetRequiredService<I_90_001_MySqlDataAccess>();
            var owned   = await sql.FetchData<int, dynamic>($"select Id from {main}.UsersCompany where OwnerId = @UserId order by Id", new { UserId = userId }, conn);
            foreach (var id in owned) if (!ids.Contains(id)) ids.Add(id);
        }
        catch (Exception ex)
        {
            sp.GetRequiredService<ILoggerFactory>().CreateLogger("Migrations").LogError(ex, "Migrations : owned companies of user {UserId} could not be listed.", userId);
        }

        foreach (var id in ids) await RunCompany(sp, id);
    }

    // -- Numbered steps : 1 = everything the table makers did before the numbering (RunCompanySchemas) --
    // -- a new change = a new step with the next number; each step is stamped per company in Main.CompanyMigrations --
    private record Step(int Version, string Name, Func<IServiceProvider, CompanySchemas, string, bool> Needs, Func<IServiceProvider, CompanySchemas, string, Task> Run);

    private static readonly Step[] Steps =
    [
        new(2, "Attendance Period : EmpDTR tables and menu",
            (sp, c, conn) => !string.IsNullOrWhiteSpace(c.PISSchema),
            async (sp, c, conn) =>
            {
                var db   = sp.GetRequiredService<I_90_001_MySqlDataAccess>();
                var pis  = c.PISSchema!.Trim();

                // -- copies made in the OPay schema by an earlier try : all four tables live in the PIS schema --
                var opay = (c.OldPay ?? string.Empty).Trim();
                if (opay.Length > 0 && !opay.Equals(pis, StringComparison.OrdinalIgnoreCase) && System.Text.RegularExpressions.Regex.IsMatch(opay, @"^\w+$"))
                    foreach (var t in new[] { "EmpDTRDtl", "EmpDTRHdr", "TempEmpDTRDtl", "TempEmpDTRHdr" })
                        await db.ExecuteCmd($"DROP TABLE IF EXISTS {opay}.{t}", new { }, conn);

                await sp.GetRequiredService<I_00MainPisTblMakerAccess>()._01EmpDtr(pis, conn);
                await sp.GetRequiredService<I_20_002_PayTblMaker>()._01AttendancePeriodMenu(conn);
            })
        ,
        new(3, "Attendance Period : payrollprd Status column",
            (sp, c, conn) => !string.IsNullOrWhiteSpace(c.OldPay),
            async (sp, c, conn) => await sp.GetRequiredService<IOldPay_TblMakerDataAccess>()._01PayrollprdStatus(c.OldPay!.Trim(), conn))
        ,
        new(4, "Payroll group : payrollgrp_client table",
            (sp, c, conn) => !string.IsNullOrWhiteSpace(c.OldPay),
            async (sp, c, conn) => await sp.GetRequiredService<IOldPay_TblMakerDataAccess>()._01PayrollgrpClient(c.OldPay!.Trim(), conn))
        ,
        new(5, "Company information : Coinfo EmpnumberAutomation and CanMigrateEmpRecord columns",
            (sp, c, conn) => !string.IsNullOrWhiteSpace(c.OldPis),
            async (sp, c, conn) => await sp.GetRequiredService<IOldPis_TblMakerDataAccess>()._01CoinfoTable(c.OldPis!.Trim(), conn))
        ,
        new(6, "Employee portal punch : AttPunchPhotos table",
            (sp, c, conn) => !string.IsNullOrWhiteSpace(c.PISSchema),
            async (sp, c, conn) => await sp.GetRequiredService<I_00MainPisTblMakerAccess>()._01AttPunchPhotos(c.PISSchema!.Trim(), conn))
        ,
        new(7, "Inventory : Inv tables in OPis",
            (sp, c, conn) => !string.IsNullOrWhiteSpace(c.OldPis),
            async (sp, c, conn) => await sp.GetRequiredService<IOldPis_TblMakerDataAccess>()._01Inventory(c.OldPis!.Trim(), conn))
        ,
        new(8, "Inventory : InvSupplier and InvReceivingHdr tables in OPis",
            (sp, c, conn) => !string.IsNullOrWhiteSpace(c.OldPis),
            async (sp, c, conn) => await sp.GetRequiredService<IOldPis_TblMakerDataAccess>()._01Inventory(c.OldPis!.Trim(), conn))
        ,
        new(9, "Inventory : PostedDate and PostedBy columns in InvReceivingHdr",
            (sp, c, conn) => !string.IsNullOrWhiteSpace(c.OldPis),
            async (sp, c, conn) => await sp.GetRequiredService<IOldPis_TblMakerDataAccess>()._01Inventory(c.OldPis!.Trim(), conn))
        ,
        new(10, "Inventory : VoidDate and VoidBy columns in InvReceivingHdr, InvTags seed",
            (sp, c, conn) => !string.IsNullOrWhiteSpace(c.OldPis),
            async (sp, c, conn) => await sp.GetRequiredService<IOldPis_TblMakerDataAccess>()._01Inventory(c.OldPis!.Trim(), conn))
        ,
        new(11, "Inventory : InvIssuanceHdr and InvIssuanceDtl tables in OPis",
            (sp, c, conn) => !string.IsNullOrWhiteSpace(c.OldPis),
            async (sp, c, conn) => await sp.GetRequiredService<IOldPis_TblMakerDataAccess>()._01Inventory(c.OldPis!.Trim(), conn))
        ,
        new(12, "Inventory : Accountability (DocType, QtyReturned, InvReturn) in OPis",
            (sp, c, conn) => !string.IsNullOrWhiteSpace(c.OldPis),
            async (sp, c, conn) => await sp.GetRequiredService<IOldPis_TblMakerDataAccess>()._01Inventory(c.OldPis!.Trim(), conn))
        ,
        new(13, "Inventory : ApproverId column in InvRequestHdr",
            (sp, c, conn) => !string.IsNullOrWhiteSpace(c.OldPis),
            async (sp, c, conn) => await sp.GetRequiredService<IOldPis_TblMakerDataAccess>()._01Inventory(c.OldPis!.Trim(), conn))
        ,
        new(14, "Inventory : DivId column in InvRequestHdr and InvIssuanceHdr",
            (sp, c, conn) => !string.IsNullOrWhiteSpace(c.OldPis),
            async (sp, c, conn) => await sp.GetRequiredService<IOldPis_TblMakerDataAccess>()._01Inventory(c.OldPis!.Trim(), conn))
        ,
        new(15, "Inventory : RequestedEmpNumber column in InvRequestHdr",
            (sp, c, conn) => !string.IsNullOrWhiteSpace(c.OldPis),
            async (sp, c, conn) => await sp.GetRequiredService<IOldPis_TblMakerDataAccess>()._01Inventory(c.OldPis!.Trim(), conn))
        ,
        new(16, "Inventory : Adjustment (InvAdjustmentHdr, InvAdjustmentDtl)",
            (sp, c, conn) => !string.IsNullOrWhiteSpace(c.OldPis),
            async (sp, c, conn) => await sp.GetRequiredService<IOldPis_TblMakerDataAccess>()._01Inventory(c.OldPis!.Trim(), conn))
        ,
        new(17, "PIS transactions : Recall tables, EmpNumber columns, Deviation Control_No 12",
            (sp, c, conn) => !string.IsNullOrWhiteSpace(c.PISSchema),
            async (sp, c, conn) => await sp.GetRequiredService<I_00MainPisTblMakerAccess>()._01PisTransactionsRecall(c.PISSchema!.Trim(), conn))
        ,
        new(18, "PIS transactions : Status column in Deviation",
            (sp, c, conn) => !string.IsNullOrWhiteSpace(c.PISSchema),
            async (sp, c, conn) => await sp.GetRequiredService<I_00MainPisTblMakerAccess>()._01PisTransactionsRecall(c.PISSchema!.Trim(), conn))
    ];

    // -- appsettings "MigrationRun" : empty = only the steps not yet stamped; "2" or "2,3" = run these steps again; "all" = step 1 (everything) and all the steps --
    private static async Task RunCompanySteps(IServiceProvider sp, I_90_001_MySqlDataAccess sql, ILogger log, IConfiguration config, string main, string mainPis, string conn, int companyId)
    {
        await sql.ExecuteCmd($@"CREATE TABLE IF NOT EXISTS {main}.CompanyMigrations (
                                    CompanyId INT NOT NULL, Version INT NOT NULL, Name VARCHAR(100) NOT NULL DEFAULT '', AppliedAt DATETIME NOT NULL,
                                    PRIMARY KEY (CompanyId, Version)) ENGINE=InnoDB DEFAULT CHARSET=latin1", new { }, conn);

        var applied = (await sql.FetchData<int, dynamic>($"select Version from {main}.CompanyMigrations where CompanyId = @Id", new { Id = companyId }, conn)).ToHashSet();
        var force   = (config.GetValue<string>("MigrationRun") ?? string.Empty).Trim();
        bool all    = force.Equals("all", StringComparison.OrdinalIgnoreCase);
        var forced  = force.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Where(x => int.TryParse(x, out _)).Select(int.Parse).ToHashSet();

        async Task Stamp(int version, string name)
        {
            await sql.ExecuteCmd($@"INSERT INTO {main}.CompanyMigrations (CompanyId, Version, Name, AppliedAt) VALUES (@Id, @Version, @Name, now())
                                    ON DUPLICATE KEY UPDATE AppliedAt = now()", new { Id = companyId, Version = version, Name = name }, conn);
            applied.Add(version);
        }

        if (all)
        {
            await RunCompanySchemas(sp, sql, log, main, mainPis, conn, companyId);
            await Stamp(1, "Table makers before numbering");
        }
        else if (applied.Count == 0)
        {
            await Stamp(1, "Table makers before numbering (assumed done)");
            log.LogInformation("Migrations : company {CompanyId} had no stamp, step 1 is assumed done", companyId);
        }

        var c = (await sql.FetchData<CompanySchemas, dynamic>(
            $"select PISSchema, AMSSchema, PaySchema, AcctgSchema, OldPis, OldPay, CountryId from {main}.UsersCompany where Id = @Id",
            new { Id = companyId }, conn)).FirstOrDefault();
        if (c == null) return;

        foreach (var step in Steps.OrderBy(s => s.Version))
        {
            if (!all && !forced.Contains(step.Version) && applied.Contains(step.Version)) continue;
            if (!step.Needs(sp, c, conn)) { log.LogWarning("Migrations : step {Version} skipped, the company has no schema for it", step.Version); continue; }

            log.LogInformation("Migrations : step {Version} {Name}", step.Version, step.Name);
            await step.Run(sp, c, conn);
            await Stamp(step.Version, step.Name);
        }
    }

    // -- The company's schemas that exist on this server, each schema run once ------------------------------
    private static async Task RunCompanySchemas(IServiceProvider sp, I_90_001_MySqlDataAccess sql, ILogger log, string main, string mainPis, string conn, int companyId)
    {
        var pis     = sp.GetRequiredService<I_00MainPisTblMakerAccess>();
        var ams     = sp.GetRequiredService<IAMSTableMaker>();
        var pay     = sp.GetRequiredService<I_20_002_PayTblMaker>();
        var acctg   = sp.GetRequiredService<I_AcctgTableMaker>();
        var oldPis  = sp.GetRequiredService<IOldPis_TblMakerDataAccess>();
        var oldPay  = sp.GetRequiredService<IOldPay_TblMakerDataAccess>();
        var register = sp.GetRequiredService<I_00RegisterDataAccess>();

        var existing = (await sql.FetchData<string, dynamic>("select lower(schema_name) from information_schema.schemata", new { }, conn))
                       .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var reserved = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { main, mainPis, "MainPay", "mysql", "sys", "information_schema", "performance_schema" };
        var done     = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        bool Exists(string? schema) => !string.IsNullOrWhiteSpace(schema)
                                    && System.Text.RegularExpressions.Regex.IsMatch(schema.Trim(), @"^\w+$")
                                    && existing.Contains(schema.Trim())
                                    && !reserved.Contains(schema.Trim());
        bool Pick(string? schema)   => Exists(schema) && done.Add(schema!.Trim());

        var c = (await sql.FetchData<CompanySchemas, dynamic>(
            $"select PISSchema, AMSSchema, PaySchema, AcctgSchema, OldPis, OldPay, CountryId from {main}.UsersCompany where Id = @Id",
            new { Id = companyId }, conn)).FirstOrDefault();
        if (c == null) return;

        // -- First : '0000-00-00' defaults block every ALTER in strict mode (e.g. AttDaily.PunchDate) --
        var tblMaker = sp.GetRequiredService<I_00MainTblMakerAccess>();
        foreach (var schema in new[] { c.PISSchema, c.AMSSchema, c.PaySchema, c.AcctgSchema, c.OldPis, c.OldPay }
                                   .Where(Exists).Select(s => s!.Trim()).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            log.LogInformation("Migrations : zero-date defaults {Schema}", schema);
            await tblMaker._03ZeroDateDefaults(schema, conn);
        }

        if (Pick(c.PISSchema))
        {
            log.LogInformation("Migrations : PIS {Schema}", c.PISSchema);
            await pis._01MainPisTableInternal(c.PISSchema!.Trim(), conn);
            await pis._01MainPisTable(c.PISSchema!.Trim(), conn);
        }
        // -- AMS : its own schema when it exists, else the PIS schema (AMS is kept there for now) --
        string? amsSchema = Exists(c.AMSSchema) ? c.AMSSchema!.Trim() : Exists(c.PISSchema) ? c.PISSchema!.Trim() : null;
        if (amsSchema != null)
        {
            log.LogInformation("Migrations : AMS {Schema}", amsSchema);
            await ams._01AMSTable(amsSchema, conn);
        }
        if (Pick(c.PaySchema))
        {
            log.LogInformation("Migrations : Pay {Schema}", c.PaySchema);
            await pay._01(c.PaySchema!.Trim(), "PH", conn);
            if (c.CountryId == 2) await pay._01PH(c.PaySchema!.Trim(), "PH", conn);
        }
        if (Pick(c.AcctgSchema))
        {
            log.LogInformation("Migrations : Acctg {Schema}", c.AcctgSchema);
            await acctg.AccountingTableMaker(c.AcctgSchema!.Trim(), conn);
        }
        if (Pick(c.OldPis))
        {
            log.LogInformation("Migrations : old PIS {Schema}", c.OldPis);
            await oldPis._01OldPisTable(c.OldPis!.Trim(), conn);
            if (Exists(c.PISSchema)) await oldPis._01OldPisRefsFromPis(c.OldPis!.Trim(), c.PISSchema!.Trim(), mainPis, conn);
            await oldPis._01OldPisDefaults(c.OldPis!.Trim(), mainPis, conn);
        }
        if (Pick(c.OldPay))
        {
            log.LogInformation("Migrations : old Pay {Schema}", c.OldPay);
            await oldPay._01OldPayTable(c.OldPay!.Trim(), conn);
            await oldPay._01OldPayMasterDefaults(c.OldPay!.Trim(), conn);
            if (Exists(c.OldPis)) await oldPay._01OldPayDefaults(c.OldPay!.Trim(), c.OldPis!.Trim(), conn);
            await register._01PayrollGrps(c.OldPay!.Trim(), conn);
        }

        if (amsSchema != null) done.Add(amsSchema);
        await CharsetLatin1(sp, log, conn, done.ToArray());
    }

    // -- Patch : utf8mb4 tables left by the older table makers are converted to latin1 (MySQL 5.5 and 8) --
    // -- Tables with text that latin1 cannot hold are only logged; they stay as they are --
    private static async Task CharsetLatin1(IServiceProvider sp, ILogger log, string conn, params string[] schemas)
    {
        var maker = sp.GetRequiredService<I_00MainTblMakerAccess>();
        foreach (var schema in schemas.Where(s => !string.IsNullOrWhiteSpace(s)).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var skipped = await maker._03CharsetLatin1(schema.Trim(), conn);
            if (skipped.Count > 0)
                log.LogWarning("Migrations : {Schema} kept in utf8mb4, text does not fit latin1 : {Tables}", schema, string.Join(", ", skipped));
        }
    }

    private static object? Scalar(System.Data.IDbConnection cn, string sqlText)
    {
        using var cmd = cn.CreateCommand();
        cmd.CommandText = sqlText;
        return cmd.ExecuteScalar();
    }
}
