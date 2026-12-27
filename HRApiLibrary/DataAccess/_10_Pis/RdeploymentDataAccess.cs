using HRApiLibrary.DataAccess._10_Pis.Interface;
using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class RdeploymentDataAccess : IRdeploymentDataAccess
{

    private readonly I_90_001_MySqlDataAccess _sql;

    public RdeploymentDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<RdeploymentModel?> _01(RdeploymentModel Rdeployment, string? schema, string? conn)
    {
        string? sql = $@"Insert into {schema}.Rdeployment (SName, Name) values (@SName, @Name); 
                        SELECT * FROM {schema}.Rdeployment WHERE ID = (SELECT @@IDENTITY); ";
        var res = await _sql.FetchData<RdeploymentModel?, dynamic>(sql, Rdeployment, conn);
        return res.FirstOrDefault();
    }


    public async Task<RdeploymentModel?> _02(int? id, string? schema, string? conn)
    {
        string? sql = $@"select  * from {schema}.Rdeployment where Id = @Id";
        var data = await _sql.FetchData<RdeploymentModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<List<RdeploymentModel?>?> _02(string? schema, string? conn)
    {
        string? sql = $@"select  * from {schema}.Rdeployment order by Name";
        var data = await _sql.FetchData<RdeploymentModel?, dynamic>(sql, new { }, conn);
        return data;
    }


    public async Task<RdeploymentModel?> _03(int? id, RdeploymentModel Rdeployment, string? schema, string? conn)
    {
        string? sql = $@"Update {schema}.Rdeployment set SName = @SName, Name = @Name where Id = @Id;";
        await _sql.ExecuteCmd<dynamic>(sql, Rdeployment, conn);

        sql = $@" select  * from {schema}.Rdeployment x where x.Id = @Id ;";
        var data = await _sql.FetchData<RdeploymentModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task _01Sync(string? sname, string? name, string? schema, string? conn)
    {
        if (string.IsNullOrWhiteSpace(sname)) return;

        var update = $@"Update {schema}.Rdeployment set Name = @Name where Sname = @Sname;";
        await _sql.ExecuteCmd<dynamic>(update, new { Sname = sname.Trim(), Name = name?.Trim() }, conn);

        var insert = $@"Insert into {schema}.Rdeployment (Sname, Name)
                        select @Sname, @Name from dual
                        where not exists (select 1 from {schema}.Rdeployment where Sname = @Sname);";
        await _sql.ExecuteCmd<dynamic>(insert, new { Sname = sname.Trim(), Name = name?.Trim() }, conn);
    }

    public async Task _01SyncMany(List<RdeploymentModel> items, string? schema, string? conn)
    {
        var existing = await _02(schema, conn) ?? new();
        var bySname  = existing.Where(e => e != null && !string.IsNullOrWhiteSpace(e.Sname))
                               .GroupBy(e => e!.Sname!.Trim(), StringComparer.OrdinalIgnoreCase)
                               .ToDictionary(g => g.Key, g => g.First()!, StringComparer.OrdinalIgnoreCase);

        foreach (var item in items)
        {
            var sname = item.Sname?.Trim();
            if (string.IsNullOrWhiteSpace(sname)) continue;

            if (!bySname.TryGetValue(sname, out var current)) await _01Sync(sname, item.Name, schema, conn);
            else if (!string.Equals(current.Name?.Trim(), item.Name?.Trim(), StringComparison.Ordinal)) await _01Sync(sname, item.Name, schema, conn);
        }
    }

    public async Task _04BySname(string? sname, string? schema, string? conn)
    {
        if (string.IsNullOrWhiteSpace(sname)) return;

        string? sql = $@"Delete from {schema}.Rdeployment
                         where Sname = @Sname
                           and not exists (select 1 from {schema}.Deprec d where d.IdDeployment = Rdeployment.Id)
                           and not exists (select 1 from {schema}.Trandeployment t where t.IdDeployment = Rdeployment.Id)
                           and not exists (select 1 from {schema}.Trandeploymentapproval a where a.IdDeployment = Rdeployment.Id);";
        await _sql.ExecuteCmd<dynamic>(sql, new { Sname = sname.Trim() }, conn);
    }

    public async Task<RdeploymentModel?> _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"Delete from {schema}.Rdeployment where Id = @Id;";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);

        sql = $@" select  * from {schema}.Rdeployment x where x.Id = @Id ;";
        var data = await _sql.FetchData<RdeploymentModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }
}