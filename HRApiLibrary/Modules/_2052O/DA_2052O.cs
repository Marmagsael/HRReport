using HRApiLibrary.DataAccess._90_Utils.Interface;

namespace HRApiLibrary.Modules._2052O;

public class M2052_Company
{
    public int Id { get; set; }
    public string CompanyName { get; set; } = "";
    public string OldPis { get; set; } = "";
}

public class M2052_Col
{
    public string TableName { get; set; } = "";
    public string ColumnName { get; set; } = "";
    public string Extra { get; set; } = "";
}

public class M2052_Table
{
    public string Name { get; set; } = "";
    public int Rows { get; set; }
}

public class M2052_MigrateResult
{
    public string Table { get; set; } = "";
    public int Rows { get; set; }
    public string Action { get; set; } = "";
}

public class DA_2052O : IDA_2052O
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public DA_2052O(I_90_001_MySqlDataAccess sql) { _sql = sql; }

    // -- the other companies of the same owner that have an old PIS schema --
    public async Task<List<M2052_Company>> _02TargetCompanies(string? mainSchema, string? currentOpis, string? conn)
    {
        string sql = $@"select c.Id, c.CompanyName, c.OldPis from {mainSchema}.UsersCompany c
                         where c.OwnerId = (select x.OwnerId from {mainSchema}.UsersCompany x where x.OldPis = @Opis limit 1)
                           and c.OldPis <> @Opis and ifnull(c.OldPis, '') <> ''
                         order by c.CompanyName";
        return await _sql.FetchData<M2052_Company, dynamic>(sql, new { Opis = currentOpis }, conn) ?? [];
    }

    private async Task<Dictionary<string, List<M2052_Col>>> Meta(string schema, string? conn)
    {
        var rows = await _sql.FetchLegacy<M2052_Col, dynamic>(
            @"select table_name TableName, column_name ColumnName, extra Extra from information_schema.columns
               where table_schema = @S order by table_name, ordinal_position", new { S = schema }, conn) ?? [];
        return rows.GroupBy(r => r.TableName.ToLower()).ToDictionary(g => g.Key, g => g.ToList());
    }

    private static string? Key(Dictionary<string, List<M2052_Col>> meta, string table)
        => meta.TryGetValue(table.ToLower(), out var cols) ? cols.FirstOrDefault(c => c.ColumnName.Equals("empnumber", StringComparison.OrdinalIgnoreCase))?.ColumnName : null;

    private static string Common(Dictionary<string, List<M2052_Col>> src, Dictionary<string, List<M2052_Col>> dst, string table)
    {
        if (!src.TryGetValue(table.ToLower(), out var sc) || !dst.TryGetValue(table.ToLower(), out var dc)) return "";
        var srcNames = sc.Select(c => c.ColumnName.ToLower()).ToHashSet();
        return string.Join(",", dc.Where(c => srcNames.Contains(c.ColumnName.ToLower()) && !c.Extra.Contains("auto_increment", StringComparison.OrdinalIgnoreCase)).Select(c => $"`{c.ColumnName}`"));
    }

    // -- tables of the source schema that hold the employee's records (have an EmpNumber column), with the employee's row count --
    public async Task<List<M2052_Table>> _02EmployeeTables(string srcSchema, string empNumber, string? conn)
    {
        var meta = await Meta(srcSchema, conn);
        var list = new List<M2052_Table>();
        foreach (var t in meta.Keys.OrderBy(k => k))
        {
            var key = Key(meta, t);
            if (key == null || t == "empmas") continue;
            var cnt = (await _sql.FetchLegacy<int, dynamic>($"select count(*) from {srcSchema}.`{meta[t][0].TableName}` where `{key}` = @E", new { E = empNumber }, conn) ?? []).FirstOrDefault();
            if (cnt > 0) list.Add(new M2052_Table { Name = meta[t][0].TableName, Rows = cnt });
        }
        return list;
    }

    // -- empmas is inserted when the Empnumber is not in the target, otherwise updated; detail tables are replaced for that Empnumber --
    public async Task<List<M2052_MigrateResult>> _01Migrate(string srcSchema, string dstSchema, string empNumber, List<string> tables, string? conn)
    {
        var result = new List<M2052_MigrateResult>();
        var src = await Meta(srcSchema, conn);
        var dst = await Meta(dstSchema, conn);

        var empCols = Common(src, dst, "empmas");
        var exists = (await _sql.FetchLegacy<int, dynamic>($"select count(*) from {dstSchema}.empmas where EmpNumber = @E", new { E = empNumber }, conn) ?? []).FirstOrDefault() > 0;

        if (exists)
        {
            var sets = string.Join(",", empCols.Split(',').Where(c => c.Trim('`').ToLower() != "empnumber").Select(c => $"d.{c} = s.{c}"));
            await _sql.ExecuteLegacyCmd<dynamic>($@"update {dstSchema}.empmas d join {srcSchema}.empmas s on s.EmpNumber = d.EmpNumber set {sets} where d.EmpNumber = @E", new { E = empNumber }, conn);
        }
        else
        {
            await _sql.ExecuteLegacyCmd<dynamic>($@"insert into {dstSchema}.empmas ({empCols}) select {empCols} from {srcSchema}.empmas where EmpNumber = @E", new { E = empNumber }, conn);
        }
        result.Add(new M2052_MigrateResult { Table = "empmas", Rows = 1, Action = exists ? "Updated" : "Inserted" });

        foreach (var t in tables)
        {
            var dstKey = Key(dst, t);
            var srcKey = Key(src, t);
            var cols = Common(src, dst, t);
            if (dstKey == null || srcKey == null || string.IsNullOrWhiteSpace(cols)) continue;

            var before = (await _sql.FetchLegacy<int, dynamic>($"select count(*) from {dstSchema}.`{t}` where `{dstKey}` = @E", new { E = empNumber }, conn) ?? []).FirstOrDefault();
            await _sql.ExecuteLegacyCmd<dynamic>($"delete from {dstSchema}.`{t}` where `{dstKey}` = @E", new { E = empNumber }, conn);
            await _sql.ExecuteLegacyCmd<dynamic>($"insert into {dstSchema}.`{t}` ({cols}) select {cols} from {srcSchema}.`{t}` where `{srcKey}` = @E", new { E = empNumber }, conn);
            var after = (await _sql.FetchLegacy<int, dynamic>($"select count(*) from {dstSchema}.`{t}` where `{dstKey}` = @E", new { E = empNumber }, conn) ?? []).FirstOrDefault();
            result.Add(new M2052_MigrateResult { Table = t, Rows = after, Action = before > 0 ? "Updated" : "Inserted" });
        }
        return result;
    }
}

public interface IDA_2052O
{
    Task<List<M2052_Company>> _02TargetCompanies(string? mainSchema, string? currentOpis, string? conn);
    Task<List<M2052_Table>> _02EmployeeTables(string srcSchema, string empNumber, string? conn);
    Task<List<M2052_MigrateResult>> _01Migrate(string srcSchema, string dstSchema, string empNumber, List<string> tables, string? conn);
}
