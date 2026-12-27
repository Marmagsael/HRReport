using HRApiLibrary.DataAccess._90_Utils;
using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis.OPis;
using HRApiLibrary.Models._90_Utils;
using MySqlX.XDevAPI;

namespace HRApiLibrary.DataAccess._10_Pis.OPis;

public class OClientDataAccess : IOClientDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;
    public OClientDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<OClientModel?> _01(OClientModel client, string? schema, string? conn)
    {
        string? sql = $@"Insert into {schema}.Client 
							(CLNUMBER, CLNAME, ADDR1, ADDR2, AREACODE, TEL1, FAXNO, PARENT, RATE, 
							 BILLRATE, ASSIST, STATUS, COLARATE, ND_RATE, RETIRATE, UNIFRATE, FDIRATE, 
							 OTRATE, TIN, CONT, USED, CONTACT, POSTPERIOD, BATCHX, FSSSEE, FSSSER, FECC, FMEDEE, 
							 FMEDER, Remarks, contStart, contEnd, parentcd, maxsss, maxphic, ContExp, HavTax, MinRate, 
							 MealAllow, withUniform, withRetirement, region, ecolaRevised, ctpaRate, withCTPA, seaRate, 
							 withSEA, payprd, sgcode, isTrucking, isLumpsum, IsMotherUnit) values 
							(@CLNUMBER, @CLNAME, @ADDR1, @ADDR2, @AREACODE, @TEL1, @FAXNO, @PARENT, IFNULL(@RATE,0), 
							 @BILLRATE, @ASSIST, @STATUS, IFNULL(@COLARATE,0), @ND_RATE, @RETIRATE, @UNIFRATE, @FDIRATE, 
							 @OTRATE, @TIN, @CONT, @USED, @CONTACT, @POSTPERIOD, @BATCHX, @FSSSEE, @FSSSER, @FECC, @FMEDEE, 
							 @FMEDER, @Remarks, @contStart, @contEnd, IFNULL(@parentcd,''), IFNULL(@maxsss,0), IFNULL(@maxphic,0), @ContExp, IFNULL(@HavTax,1), IFNULL(@MinRate,0), 
							 IFNULL(@MealAllow,0), IFNULL(@withUniform,0), IFNULL(@withRetirement,0), @region, IFNULL(@ecolaRevised,0), @ctpaRate, @withCTPA, NULLIF(@seaRate,''), 
							 @withSEA, IFNULL(@payprd,''), IFNULL(@sgcode,''), @isTrucking, @isLumpsum, IFNULL(@IsMotherUnit,0))";


        bool autoCode = string.IsNullOrWhiteSpace(client.ClNumber);
        for (int attempt = 0; ; attempt++)
        {
            if (autoCode)
            {
                int? next = await _02ByMaxClNumber(schema, conn);
                client.ClNumber = (next ?? 1).ToString("D5");
            }

            try
            {
                await _sql.ExecuteLegacyCmd<dynamic>(sql, client, conn);
                break;
            }
            catch (MySql.Data.MySqlClient.MySqlException ex) when (ex.Number == 1062 && autoCode && attempt < 9 && !ex.Message.Contains("uq_client_clname"))
            {
            }
        }

        sql = $@"Select * FROM {schema}.client WHERE TRIM(UPPER(CLNUMBER)) = TRIM(UPPER(@ClNumber)) ";
        var data = await _sql.FetchLegacy<OClientModel?, dynamic>(sql, new { client.ClNumber }, conn);
        return data.FirstOrDefault();


    }


    public async Task<int?> _02ByMaxClNumber( string? schema, string? conn)
    {

        var sql = $@"select  IFNULL(MAX(CAST(clnumber AS UNSIGNED)), 0) + 1 from {schema}.Client ";
        var clnumber = await _sql.FetchLegacy<int?, dynamic>(sql, new {  }, conn);
        return clnumber.FirstOrDefault();
    }

    public async Task<int> _02CheckIfExist(string? clNumber, string? schema, string? opisSchema, string? opaySchema, string? conn)
    {
        // PIS tables hold RDeployment.Id, not the client code
        var id = (await _sql.FetchData<int?, dynamic>($"select Id from {schema}.RDeployment where Sname = @ClNumber", new { ClNumber = clNumber }, conn)).FirstOrDefault();

        string? sql = $@"select (select count(*) from {opisSchema}.Empmas where Client_ = @ClNumber)
                              + (select count(*) from {opisSchema}.MoveHdr where ClNumber = @ClNumber)
                              + (select count(*) from {opisSchema}.DevTran where ClNumber = @ClNumber)
                              + (select count(*) from {opisSchema}.InvRequestHdr where ClNumber = @ClNumber)
                              + (select count(*) from {opisSchema}.InvIssuanceHdr where ClNumber = @ClNumber)
                              + (select count(*) from {opisSchema}.InvAccountabilityHdr where ClNumber = @ClNumber or FromClNumber = @ClNumber)
                              + (select count(*) from {opisSchema}.DepRec where IdDeployment = @Id)
                              + (select count(*) from {schema}.DepRec where IdDeployment = @Id)
                              + (select count(*) from {schema}.EmpBlockPost where DeploymentId = @Id)
                              + (select count(*) from {schema}.TranDeployment where IdDeployment = @Id)
                              + (select count(*) from {schema}.TranDeploymentApproval where IdDeployment = @Id)
                              + (select count(*) from {schema}.TranReinstatement where IdDeployment = @Id)
                              + (select count(*) from {schema}.TranReinstatementApproval where IdDeployment = @Id)
                              + (select count(*) from {opaySchema}.PayrollGrp_Client where ClNumber = @ClNumber)
                              + (select count(*) from {opaySchema}.Fixed_Earnings_Grp where ClNumber = @ClNumber)
                              + (select count(*) from {opaySchema}.DedMandatoryExemption where ClNumber = @ClNumber)
                              + (select count(*) from {opaySchema}.TblTranDeployment where ClNumber = @ClNumber)
                              + (select count(*) from {opaySchema}.PisVal_EmpDeploymentHist where Client_ = @ClNumber) as Cnt";
        var data = await _sql.FetchLegacy<int, dynamic>(sql, new { ClNumber = clNumber, Id = id }, conn);
        return data.FirstOrDefault();
    }


    public async Task<List<OClientModel?>?> _02ByClNumbers(string? clnumber, string? schema, string? conn)
    {
       
        var sql = $@"select  * from {schema}.Client where ClNumber = @ClNumber order by ClName ";
        var data = await _sql.FetchLegacy<OClientModel?, dynamic>(sql, new { ClNumber = clnumber }, conn);
        return data;
    }

    public async Task<List<OClientModel?>?> _02ByStatuss(string? status, string? schema, string? conn)
    {


        var sql         = $@"select  * from {schema}.Client where Status = @Status order by ClName ";
        var data    = await _sql.FetchLegacy<OClientModel?, dynamic>(sql, new { Status = status }, conn);
        return data;
    }


    public async Task<List<OClientModel?>?> _02( string? schema, string? conn)
    {
   

        var sql = $@"select  * from {schema}.Client  order by ClName ";
        var data = await _sql.FetchLegacy<OClientModel?, dynamic>(sql, new {  }, conn);
        return data;
    }




    public async Task<List<OClientModel?>?> _02ByStatuses(List<string> statuses, string? schema, string? conn)
    {
     

        var sql = $@"select  * from {schema}.Client where Status in @Status order by ClName ";
        var data = await _sql.FetchLegacy<OClientModel?, dynamic>(sql, new { Status = statuses }, conn);
        return data;
    }

    public async Task<List<OClientModel?>?> _02ByClientName(string? clname, string?  schema, string? conn)
    {
        string? sql = @$"select * from {schema}.Client where TRIM(UPPER(clname)) = TRIM(UPPER(@ClName))";
        var data = await _sql.FetchLegacy<OClientModel?, dynamic>(sql, new { ClName = clname }, conn);
        return data;
    }

    public async Task<GridResultModel<OClientModel>> _02Grid(  GridRequestModel request, string schema,string conn)
    {





        var columns = new Dictionary<string, string>
        {
            ["ClNumber"]    = "c.ClNumber",
            ["ClName"]      = "c.ClName",
            ["AreaName"]    = "a.AreaName",
            ["ParentName"]  = "p.ClName",
            ["Status"]      = "c.Status",
            ["Addr1"]       = "c.Addr1",
            ["ContStart"]   = "c.ContStart",
            ["ContEnd"]     = "c.ContEnd",
        };

        // SORTING
        var sortColumn = columns.GetValueOrDefault(
            request.SortField,
            "c.ClName"
        );

        var sortOrder = request.SortDirection == "DESC"
            ? "DESC"
            : "ASC";

        // PARAMETERS
        var parameters = new Dictionary<string, object>
        {
            ["PageSize"] = request.PageSize,
            ["Offset"] = request.Offset
        };

        // FILTERING
        var where = GridHelperDataAccess.BuildWhere(
            request.Filters,
            columns,
            parameters
        );

       

        // COUNT
        string countSql = $@" SELECT COUNT(*) FROM {schema}.Client c
                        LEFT JOIN {schema}.Area a ON a.AreaCode = c.AreaCode
                        LEFT JOIN {schema}.Client p ON p.ClNumber = c.ParentCd
                        {where}";

        var totalResult = await _sql.FetchLegacy<int, dynamic>( countSql, parameters, conn );
        var total = totalResult?.FirstOrDefault() ?? 0;

        // DATA
        string sql1 = $@" SELECT c.*, COALESCE(a.AreaName, '-') AS AreaName,p.ClName AS ParentName
                        FROM {schema}.Client c
                        LEFT JOIN {schema}.Area a ON a.AreaCode = c.AreaCode
                        LEFT JOIN {schema}.Client p ON p.ClNumber = c.ParentCd
                        {where}
                        ORDER BY {sortColumn} {sortOrder}
                        LIMIT @Offset, @PageSize";

        var data = await _sql.FetchLegacy<OClientModel, dynamic>( sql1,parameters,conn);

        return new GridResultModel<OClientModel>
        {
            Data = data ?? new List<OClientModel>(),
            Total = total
        };
    }


    public async Task<GridResultModel<OClientModel>> _02GridWithEmpmas(GridRequestModel request, string schema, string conn)
    {


        var columns = new Dictionary<string, string>
        {
            ["ClNumber"]    = "c.ClNumber",
            ["ClName"]      = "c.ClName",
            ["AreaName"]    = "a.AreaName",
            ["ParentName"]  = "p.ClName",
            ["Status"]      = "c.Status",
            ["Addr1"]       = "c.Addr1",
            ["ContStart"]   = "c.ContStart",
            ["ContEnd"]     = "c.ContEnd",
        };

        // SORTING
        var sortColumn = columns.GetValueOrDefault(
            request.SortField,
            "c.ClName"
        );

        var sortOrder = request.SortDirection == "DESC"
            ? "DESC"
            : "ASC";

        // PARAMETERS
        var parameters = new Dictionary<string, object>
        {
            ["PageSize"] = request.PageSize,
            ["Offset"] = request.Offset
        };

        // FILTERING
        var where = GridHelperDataAccess.BuildWhere(
            request.Filters,
            columns,
            parameters
        );



        // COUNT
        string countSql = $@" SELECT COUNT(DISTINCT c.ClNumber) FROM {schema}.Client c
                                LEFT JOIN {schema}.Empmas e ON e.Client_ = c.ClNumber
                                LEFT JOIN {schema}.Position p ON p.Code = e.Position_
                                {where}";


        var totalResult = await _sql.FetchLegacy<int, dynamic>(countSql, parameters, conn);
        var total = totalResult?.FirstOrDefault() ?? 0;

        // DATA


        string sql1 = $@" SELECT   c.clnumber,
                        c.clname, c.Addr1, c.Status, 'Security Services' Job,
                        GROUP_CONCAT(DISTINCT p.name SEPARATOR ' / ') AS PersonnelPositions,
                        SUM(IF(e.sex_ = 'M', 1, 0)) AS MaleCnt,
                        SUM(IF(e.sex_ = 'F', 1, 0)) AS FemaleCnt,
                        SUM(IF(e.EmpNumber IS NOT NULL AND (e.sex_ IS NULL OR e.sex_ NOT IN ('M','F')), 1, 0)) AS OthersCnt, c.ContStart, c.ContEnd
                        FROM {schema}.Client c
                            LEFT JOIN {schema}.Empmas e  ON e.Client_ = c.ClNumber
                            LEFT JOIN {schema}.Position p  ON p.Code = e.Position_
                            {where}
                            GROUP BY c.ClNumber, c.ClName
                            ORDER BY {sortColumn} {sortOrder}
                            LIMIT @Offset, @PageSize";


        var data = await _sql.FetchLegacy<OClientModel, dynamic>(sql1, parameters, conn);

        return new GridResultModel<OClientModel>
        {
            Data = data ?? new List<OClientModel>(),
            Total = total
        };
    }


    public async Task<OClientModel?> _03(OClientModel client, string? schema, string? conn)
    {
        string? sql = $@"Update {schema}.Client set CLNUMBER = @CLNUMBER, CLNAME = @CLNAME, ADDR1 = @ADDR1, ADDR2 = @ADDR2, 
							AREACODE = @AREACODE, TEL1 = @TEL1, FAXNO = @FAXNO, PARENT = @PARENT, RATE = IFNULL(@RATE,0), 
							BILLRATE = @BILLRATE, ASSIST = @ASSIST, STATUS = @STATUS, COLARATE = IFNULL(@COLARATE,0), 
							ND_RATE = @ND_RATE, RETIRATE = @RETIRATE, UNIFRATE = @UNIFRATE, FDIRATE = @FDIRATE, 
							OTRATE = @OTRATE, TIN = @TIN, CONT = @CONT, USED = @USED, CONTACT = @CONTACT, POSTPERIOD = @POSTPERIOD, 
							BATCHX = @BATCHX, FSSSEE = @FSSSEE, FSSSER = @FSSSER, FECC = @FECC, FMEDEE = @FMEDEE, 
							FMEDER = @FMEDER, Remarks = @Remarks, contStart = @contStart, 
							contEnd = @contEnd, parentcd = IFNULL(@parentcd,''), maxsss = IFNULL(@maxsss,0), maxphic = IFNULL(@maxphic,0), 
							ContExp = @ContExp, HavTax = IFNULL(@HavTax,1), MinRate = IFNULL(@MinRate,0), MealAllow = IFNULL(@MealAllow,0), 
							withUniform = IFNULL(@withUniform,0), withRetirement = IFNULL(@withRetirement,0), region = @region, 
							ecolaRevised = IFNULL(@ecolaRevised,0), ctpaRate = @ctpaRate, withCTPA = @withCTPA, seaRate = NULLIF(@seaRate,''), 
							withSEA = @withSEA, payprd = IFNULL(@payprd,''), sgcode = IFNULL(@sgcode,''), isTrucking = @isTrucking, 
							isLumpsum = @isLumpsum, IsMotherUnit = IFNULL(@IsMotherUnit,0)  where TRIM(UPPER(ClNumber)) = TRIM(UPPER(@ClNumber));
						select  * from {schema}.Client  where TRIM(UPPER(ClNumber)) = TRIM(UPPER(@ClNumber)) ;";
        var data = await _sql.FetchLegacy<OClientModel?, dynamic>(sql, client, conn);
        return data?.FirstOrDefault();
    }


   
    public async Task<OClientModel?> _04(string? clNumber, string? schema, string? conn)
    {
        string? sql = $@"Delete from {schema}.Client where TRIM(UPPER(CLNUMBER)) = TRIM(UPPER(@ClNumber)) ;";
        await _sql.ExecuteLegacyCmd<dynamic>(sql, new { ClNumber = clNumber }, conn);

        sql = $@" select  * from {schema}.Client x where TRIM(UPPER(CLNUMBER)) = TRIM(UPPER(@ClNumber)) ;";
        var data = await _sql.FetchLegacy<OClientModel?, dynamic>(sql, new { ClNumber = clNumber }, conn);
        return data?.FirstOrDefault();
    }
}

public interface IOClientDataAccess
{
    Task<OClientModel?> _01(OClientModel client, string? schema, string? conn);
    Task<List<OClientModel?>?> _02(string? schema, string? conn);
    Task<int?>                  _02ByMaxClNumber(string? schema, string? conn);
    Task<int> _02CheckIfExist(string? clNumber, string? schema, string? opisSchema, string? opaySchema, string? conn);
    Task<List<OClientModel?>?> _02ByClNumbers(string? clnumber, string? schema, string? conn);
    Task<List<OClientModel?>?> _02ByStatuss(string? status, string? schema, string? conn);
    Task<List<OClientModel?>?> _02ByClientName(string? clname, string? schema, string? conn);
    Task<List<OClientModel?>?> _02ByStatuses(List<string> statuses, string? schema, string? conn);
    Task<GridResultModel<OClientModel>> _02Grid(GridRequestModel request, string schema, string conn);
    Task<GridResultModel<OClientModel>> _02GridWithEmpmas(GridRequestModel request, string schema, string conn);
    Task<OClientModel?> _03(OClientModel client, string? schema, string? conn);
    Task<OClientModel?> _04(string? clNumber, string? schema, string? conn);
}
