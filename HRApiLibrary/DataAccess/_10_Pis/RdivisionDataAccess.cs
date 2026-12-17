using HRApiLibrary.DataAccess._10_Pis.Interface;
using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class RdivisionDataAccess : IRdivisionDataAccess
{

    private readonly I_90_001_MySqlDataAccess _sql;

    public RdivisionDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<RdivisionModel?> _01(RdivisionModel rdivision, string? schema, string? conn)
    {
        string? sql = $@"Insert into {schema}.Rdivision (SName, Name, SupervisorId) values (@SName, @Name, @SupervisorId); 
                        SELECT * FROM {schema}.Rdivision WHERE ID = (SELECT @@IDENTITY)";
        var res = await _sql.FetchData<RdivisionModel?, dynamic>(sql, rdivision, conn);
        return res.FirstOrDefault();
    }


    public async Task<RdivisionModel?> _02(int? id, string? schema, string? conn)
    {
        string? sql = $@"select  Id, SName, Name, SupervisorId from {schema}.Rdivision where Id = @Id";
        var data = await _sql.FetchData<RdivisionModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<List<RdivisionModel?>?> _02(string? schema, string? conn)
    {
        string? sql = $@"select  Id, SName, Name, SupervisorId from {schema}.Rdivision order by Name";
        var data = await _sql.FetchData<RdivisionModel?, dynamic>(sql, new { }, conn);
        return data;
    }


    public async Task<RdivisionModel?> _03(int? id, RdivisionModel rdivision, string? schema, string? conn)
    {
        string? sql = $@"Update {schema}.Rdivision set SName = @SName, Name = @Name, SupervisorId = @SupervisorId where Id = @Id;";
        await _sql.ExecuteCmd<dynamic>(sql, rdivision, conn);

        sql = $@" select  * from {schema}.Rdivision x where x.Id = @Id ;";
        var data = await _sql.FetchData<RdivisionModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<RdivisionModel?> _04(int? id, string? schema, string? conn)
    {
        string? chk = $@"select (select count(*) from {schema}.DepRec where DivId = @Id) + (select count(*) from {schema}.EmpmasGrp where DivId = @Id) as Cnt";
        var used = await _sql.FetchData<int, dynamic>(chk, new { Id = id }, conn);
        if (used.FirstOrDefault() > 0) throw new InvalidOperationException("This division is already in use and cannot be deleted.");

        string? sql = $@"Delete from {schema}.Rdivision where Id = @Id;";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);

        sql = $@" select  * from {schema}.Rdivision x where x.Id = @Id ;";
        var data = await _sql.FetchData<RdivisionModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }
}