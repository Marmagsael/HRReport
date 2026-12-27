using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;
using HRApiLibrary.Models._10_Pis.OPis;
using System.Xml.Linq;

namespace HRApiLibrary.DataAccess._10_Pis.OPis;

public class OPositionDataAccess : IOPositionDataAccess
{

    private readonly I_90_001_MySqlDataAccess _sql;

    public OPositionDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<OPositionModel?> _01(OPositionModel position, string schema, string conn)
    {
        string sql = $@"Insert into {schema}.Position (CODE, NAME, ISGUARD, sort) values (@Code, @Name, @IsGuard, @Sort)";
        await _sql.ExecuteLegacyCmd<dynamic>(sql, position, conn);

        sql = $@"SELECT * FROM {schema}.Position WHERE TRIM(UPPER(Code)) = TRIM(UPPER(@Code))";

        var data = await _sql.FetchLegacy<OPositionModel?, dynamic>(sql, new { position.Code}, conn);

        return data?.FirstOrDefault();
    }


    public async Task<OPositionModel?> _02(int id, string schema, string conn)
    {
        string sql = $@"select  CODE, NAME, ISGUARD, sort from {schema}.Position where Id = @Id";
        var data = await _sql.FetchLegacy<OPositionModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<List<OPositionModel?>?> _02( string schema, string conn)
    {
        string sql = $@"select  CODE, NAME, ISGUARD, sort from {schema}.Position order by Name";
        var data = await _sql.FetchLegacy<OPositionModel?, dynamic>(sql, new {  }, conn);
        return data;
    }

    public async Task<List<OPositionModel?>?> _02ByCodeOrByName(string code, string name, string schema, string conn)
    {
        string sql = $@"SELECT * FROM {schema}.Position  WHERE TRIM(UPPER(CODE)) = @Code  OR TRIM(UPPER(Name)) = @Name ORDER BY Name";

        var data = await _sql.FetchLegacy<OPositionModel?, dynamic>(sql, new { Code = code, Name = name}, conn);
        return data;
    }

    public async Task<int> _02CheckIfExist(string? code, string? schema, string? opisSchema, string? conn)
    {
        // DepRec and the transactions hold the position Id, not the Code
        var id = (await _sql.FetchLegacy<int?, dynamic>($"select Id from {opisSchema}.Position where Code = @Code", new { Code = code }, conn)).FirstOrDefault();

        string? sql = $@"select (select count(*) from {opisSchema}.Empmas where Position_ = @Code)
                              + (select count(*) from {opisSchema}.EmpmasArchieved where Position_ = @Code)
                              + (select count(*) from {opisSchema}.DepRec where PositionId = @Id)
                              + (select count(*) from {schema}.DepRec where PositionId = @Id)
                              + (select count(*) from {schema}.TranDeployment where IdPosition = @Id)
                              + (select count(*) from {schema}.TranDeploymentApproval where IdPosition = @Id)
                              + (select count(*) from {schema}.TranReinstatement where IdPosition = @Id)
                              + (select count(*) from {schema}.TranReinstatementApproval where IdPosition = @Id) as Cnt";
        var data = await _sql.FetchLegacy<int, dynamic>(sql, new { Code = code, Id = id }, conn);
        return data.FirstOrDefault();
    }

    public async Task<OPositionModel?> _03(string code, OPositionModel position, string schema, string conn)
    {
        var parameters = new
        {
            oldCode = code,
            position.Code,
            position.Name,
            position.Isguard,
            position.Sort
        };

        string sql = $@"UPDATE {schema}.Position SET CODE = @Code, NAME = @Name, ISGUARD = @Isguard  WHERE TRIM(UPPER(CODE))  = TRIM(UPPER(@oldCode));";

        await _sql.ExecuteLegacyCmd<dynamic>(sql, parameters, conn);

        sql = $@" SELECT * FROM {schema}.Position x  WHERE TRIM(UPPER(x.Code)) = TRIM(UPPER(@Code)) AND TRIM(UPPER(x.Name)) = TRIM(UPPER(@Name)) AND TRIM(UPPER(x.IsGuard)) = TRIM(UPPER(@IsGuard));";

        var data = await _sql.FetchLegacy<OPositionModel?, dynamic>( sql, new {  position.Code , position.Name, position.Isguard}, conn);
        return data?.FirstOrDefault();

    }

    public async Task<OPositionModel?> _04(string code, string schema, string conn)
    {
        string sql = $@"Delete from {schema}.Position WHERE TRIM(UPPER(Code)) = TRIM(UPPER(@Code));";
        await _sql.ExecuteLegacyCmd<dynamic>(sql, new { Code = code }, conn);

        sql = $@" select  * from {schema}.Position x WHERE TRIM(UPPER(Code)) = TRIM(UPPER(@Code));";
        var data = await _sql.FetchLegacy<OPositionModel?, dynamic>(sql, new { Code = code }, conn);
        return data?.FirstOrDefault();
    }

    // company PIS copy, same Id as the OPis position
    public async Task _01SyncPis(string? code, string? schema, string? opisSchema, string? conn)
    {
        string? sql = $@"Insert into {schema}.Position (Id, CODE, NAME, ISGUARD, sort)
                         select Id, CODE, NAME, ISGUARD, sort from {opisSchema}.Position where Code = @Code
                         on duplicate key update CODE = values(CODE), NAME = values(NAME), ISGUARD = values(ISGUARD)";
        await _sql.ExecuteLegacyCmd<dynamic>(sql, new { Code = code }, conn);
    }

    public async Task _04SyncPis(string? code, string? schema, string? conn)
    {
        await _sql.ExecuteLegacyCmd<dynamic>($"Delete from {schema}.Position where Code = @Code", new { Code = code }, conn);
    }
}

public interface IOPositionDataAccess
{
    Task<OPositionModel?> _01(OPositionModel position, string schema, string conn);
    Task<OPositionModel?> _02(int id, string schema, string conn);
    Task<List<OPositionModel?>?> _02ByCodeOrByName(string code, string name, string schema, string conn);
    Task<List<OPositionModel?>?> _02(string schema, string conn);
    Task<int> _02CheckIfExist(string? code, string? schema, string? opisSchema, string? conn);
    Task<OPositionModel?> _03(string code, OPositionModel position, string schema, string conn);
    Task<OPositionModel?> _04(string code, string schema, string conn);
    Task _01SyncPis(string? code, string? schema, string? opisSchema, string? conn);
    Task _04SyncPis(string? code, string? schema, string? conn);
}