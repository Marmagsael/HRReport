using HRApiLibrary.DataAccess._10_Pis.Interface;
using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class TrandeploymentapprovalDataAccess : ITrandeploymentapprovalDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public TrandeploymentapprovalDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<TrandeploymentapprovalModel?> _01(TrandeploymentapprovalModel tranmovement, string? schema, string? conn)
    {
        string? sql = $@"Insert into {schema}.Trandeploymentapproval (TranNumber, IdEmpmas, EmpNumber, PrepDate, DepStart, DepEnd, DateApproved,  Mode, IdEmploymentType, IdDivision, IdSection, IdDepartment, IdPosition, IdDesignation, IdPayrollGrp,  IdDeployment, IdApprover, MarkApprove) values (@TranNumber, @IdEmpmas, coalesce(@EmpNumber, (select e.EmpNumber from {schema}.Empmas e where e.Id = @IdEmpmas)), @PrepDate, @DepStart, @DepEnd, @DateApproved,  @Mode, @IdEmploymentType, @IdDivision, @IdSection, @IdDepartment, @IdPosition, @IdDesignation, @IdPayrollGrp, @IdDeployment, @IdApprover, @MarkApprove)";
        await _sql.ExecuteCmd<dynamic>(sql, tranmovement, conn);
        sql = $@"SELECT * FROM {schema}.Trandeploymentapproval WHERE ID = (SELECT @@IDENTITY)";

        var res = await _sql.FetchData<TrandeploymentapprovalModel?, dynamic>(sql, new { }, conn);

        return res.FirstOrDefault();
    }


    public async Task<TrandeploymentapprovalModel?> _02(int? id, string? schema, string? conn)
    {
        string? sql = $@"select  *  from {schema}.Trandeploymentapproval where Id = @Id";
        var data = await _sql.FetchData<TrandeploymentapprovalModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }


    public async Task<List<TrandeploymentModel?>?> _02SavedByEmpmasId(int? empmasId, string? schema, string? conn)
    {
        string? sql = $@"select a.*, d.Name as DeploymentName, 'Saved' as Status
                         from {schema}.Trandeploymentapproval a
                         left join {schema}.Rdeployment d on d.Id = a.IdDeployment
                         where a.IdEmpmas = @IdEmpmas
                         order by a.DepStart desc, a.Id desc;";
        return await _sql.FetchData<TrandeploymentModel?, dynamic>(sql, new { IdEmpmas = empmasId }, conn);
    }

    public async Task<TrandeploymentapprovalModel?> _02ByTrnNumber(string? trnNumber, string? schema, string? conn)
    {
        string? sql = $@"select * from {schema}.Trandeploymentapproval where TranNumber = @TranNumber";
        var data = await _sql.FetchData<TrandeploymentapprovalModel?, dynamic>(sql, new { TranNumber = trnNumber }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<TrandeploymentapprovalModel?> _02ByEmpmasId(int? empmasId, string? schema, string? conn)
    {
        string? sql = $@"select  * from {schema}.Trandeploymentapproval where IdEmpmas = @IdEmpmas and PrepDate = (select max(PrepDate) from {schema}.Trandeploymentapproval where IdEmpmas = @IdEmpmas);";
        var data = await _sql.FetchData<TrandeploymentapprovalModel?, dynamic>(sql, new { IdEmpmas = empmasId }, conn);
        return data?.FirstOrDefault();
    }


    public async Task<TrandeploymentapprovalModel?> _03(int? id, TrandeploymentapprovalModel tranmovement, string? schema, string? conn)
    {
        string? sql = $@"Update {schema}.Trandeploymentapproval set IdEmpmas = @IdEmpmas, EmpNumber = coalesce(@EmpNumber, (select e.EmpNumber from {schema}.Empmas e where e.Id = @IdEmpmas)), TranNumber = @TranNumber, PrepDate = @PrepDate, DepStart = @DepStart, DepEnd = @DepEnd, DateApproved = @DateApproved,  Mode = @Mode, IdEmploymentType = @IdEmploymentType, IdDivision = @IdDivision, IdSection = @IdSection, IdDepartment = @IdDepartment, IdPosition = @IdPosition, IdDesignation = @IdDesignation, IdPayrollGrp = @IdPayrollGrp, IdDeployment = @IdDeployment, IdApprover = @IdApprover, MarkApprove = @MarkApprove where Id = @Id;";
        await _sql.ExecuteCmd<dynamic>(sql, tranmovement, conn);

        sql = $@" select  * from {schema}.Trandeploymentapproval x where x.Id = @Id ;";
        var data = await _sql.FetchData<TrandeploymentapprovalModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<TrandeploymentapprovalModel?> _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"Delete from {schema}.Trandeploymentapproval where Id = @Id;";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);

        sql = $@" select  * from {schema}.Trandeploymentapproval x where x.Id = @Id ;";
        var data = await _sql.FetchData<TrandeploymentapprovalModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }
}
