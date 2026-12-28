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


    // -- Duplicate check : divisions that already use the code or the name --
    public async Task<List<RdivisionModel?>?> _02ByCodeorName(string? code, string? name, string? schema, string? conn)
    {
        string? sql = $@"select  Id, SName, Name, SupervisorId from {schema}.Rdivision
                        where trim(upper(SName)) = trim(upper(@Code)) or trim(upper(Name)) = trim(upper(@Name))";
        var data = await _sql.FetchData<RdivisionModel?, dynamic>(sql, new { Code = code, Name = name }, conn);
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

    // -- Records using this division, same company only : 0 = safe to delete --
    public async Task<int> _02CheckIfExist(int? id, string? schema, string? opisSchema, string? conn)
    {
        string? sql = $@"select (select count(*) from {schema}.DepRec where DivId = @Id)
                              + (select count(*) from {schema}.TranDeployment where IdDivision = @Id)
                              + (select count(*) from {schema}.TranDeploymentApproval where IdDivision = @Id)
                              + (select count(*) from {schema}.TranReinstatement where IdDivision = @Id)
                              + (select count(*) from {schema}.TranReinstatementApproval where IdDivision = @Id)
                              + (select count(*) from {opisSchema}.DepRec where DivId = @Id)
                              + (select count(*) from {opisSchema}.InvRequestHdr where DivId = @Id)
                              + (select count(*) from {opisSchema}.InvIssuanceHdr where DivId = @Id) as Cnt";
        var data = await _sql.FetchData<int, dynamic>(sql, new { Id = id }, conn);
        return data.FirstOrDefault();
    }

    public async Task<RdivisionModel?> _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"Delete from {schema}.Rdivision where Id = @Id;";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);

        sql = $@" select  * from {schema}.Rdivision x where x.Id = @Id ;";
        var data = await _sql.FetchData<RdivisionModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }
}