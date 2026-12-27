using HRApiLibrary.DataAccess._10_Pis.Interface;
using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class TranrecallDataAccess : ITranrecallDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public TranrecallDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    private const string Cols = "TranNumber, IdEmpmas, EmpNumber, Mode, TrnDate, ReportOn, IdDeployment, Reason, Prep_ById";
    private static string Vals(string schema) => $"@TranNumber, @IdEmpmas, coalesce(@EmpNumber, (select e.EmpNumber from {schema}.Empmas e where e.Id = @IdEmpmas)), @Mode, @TrnDate, @ReportOn, @IdDeployment, @Reason, @Prep_ById";

    public async Task<TranrecallModel?> _01Approval(TranrecallModel m, string? schema, string? conn)
    {
        await _sql.ExecuteCmd<dynamic>($"Insert into {schema}.Tranrecallapproval ({Cols}) values ({Vals(schema!)})", m, conn);
        var res = await _sql.FetchData<TranrecallModel?, dynamic>($"SELECT * FROM {schema}.Tranrecallapproval WHERE Id = (SELECT @@IDENTITY)", new { }, conn);
        return res.FirstOrDefault();
    }

    public async Task<TranrecallModel?> _01Tran(TranrecallModel m, string? schema, string? conn)
    {
        await _sql.ExecuteCmd<dynamic>($"Insert into {schema}.Tranrecall ({Cols}) values ({Vals(schema!)})", m, conn);
        var res = await _sql.FetchData<TranrecallModel?, dynamic>($"SELECT * FROM {schema}.Tranrecall WHERE Id = (SELECT @@IDENTITY)", new { }, conn);
        return res.FirstOrDefault();
    }

    public async Task _01History(TranrecallhistoryModel h, string? schema, string? conn)
    {
        await _sql.ExecuteCmd<dynamic>($"Insert into {schema}.Tranrecallapprovalhistory (TranNumber, Date, UserId, Status, ApproverId, ApproverRemarks) values (@TranNumber, @Date, @UserId, @Status, @ApproverId, @ApproverRemarks)", h, conn);
    }

    public async Task<List<TranrecallModel>> _02ApprovalByTrn(string? trnNumber, string? schema, string? conn)
    {
        string sql = $@"select a.*, concat(trim(e.EmpLastNm), ', ', trim(e.EmpFirstNm)) as Fullname, d.Name as DeploymentName
                        from {schema}.Tranrecallapproval a
                        left join {schema}.Empmas e on e.Id = a.IdEmpmas
                        left join {schema}.Rdeployment d on d.Id = a.IdDeployment
                        where a.TranNumber = @TranNumber order by a.Id";
        var data = await _sql.FetchData<TranrecallModel, dynamic>(sql, new { TranNumber = trnNumber }, conn);
        return data?.ToList() ?? new();
    }

    public async Task<List<TranrecallModel>> _02Approvals(string? schema, string? conn)
    {
        var data = await _sql.FetchData<TranrecallModel, dynamic>($"select * from {schema}.Tranrecallapproval order by Id", new { }, conn);
        return data?.ToList() ?? new();
    }

    public async Task<TranrecallModel?> _02ApprovalByEmpmasId(int? empmasId, string? schema, string? conn)
    {
        string sql = $"select * from {schema}.Tranrecallapproval where IdEmpmas = @IdEmpmas order by Id desc limit 1";
        var data = await _sql.FetchData<TranrecallModel?, dynamic>(sql, new { IdEmpmas = empmasId }, conn);
        return data?.FirstOrDefault();
    }

    public async Task _03Approval(int? id, TranrecallModel m, string? schema, string? conn)
    {
        string sql = $"Update {schema}.Tranrecallapproval set TrnDate = @TrnDate, ReportOn = @ReportOn, Reason = @Reason where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id, m.TrnDate, m.ReportOn, m.Reason }, conn);
    }

    public async Task _04ApprovalByTrn(string? trnNumber, string? schema, string? conn)
    {
        await _sql.ExecuteCmd<dynamic>($"Delete from {schema}.Tranrecallapproval where TranNumber = @TranNumber", new { TranNumber = trnNumber }, conn);
    }

    public async Task<List<TranrecallModel>> _02TranByTrn(string? trnNumber, string? schema, string? conn)
    {
        string sql = $@"select a.*, concat(trim(e.EmpLastNm), ', ', trim(e.EmpFirstNm)) as Fullname, d.Name as DeploymentName
                        from {schema}.Tranrecall a
                        left join {schema}.Empmas e on e.Id = a.IdEmpmas
                        left join {schema}.Rdeployment d on d.Id = a.IdDeployment
                        where a.TranNumber = @TranNumber order by a.Id";
        var data = await _sql.FetchData<TranrecallModel, dynamic>(sql, new { TranNumber = trnNumber }, conn);
        return data?.ToList() ?? new();
    }

    public async Task<List<TranrecallModel>> _02Transactions(string? text, string? mode, string? schema, string? conn)
    {
        string? like = "%" + (text ?? string.Empty).Trim() + "%";
        string sql = $@"select x.TranNumber, min(x.TrnDate) as TrnDate, min(x.ReportOn) as ReportOn, min(x.Reason) as Reason, count(*) as EmpCount, min(x.Status) as Status, min(x.Mode) as Mode
                        from (
                            select a.TranNumber, a.TrnDate, a.ReportOn, a.Reason, a.Mode, a.IdEmpmas, 'Saved' as Status from {schema}.Tranrecallapproval a
                            union all
                            select t.TranNumber, t.TrnDate, t.ReportOn, t.Reason, t.Mode, t.IdEmpmas, 'Posted' as Status from {schema}.Tranrecall t
                        ) x
                        join {schema}.Empmas e on e.Id = x.IdEmpmas
                        where x.Mode = @Mode and (x.TranNumber like @Like or e.EmpNumber like @Like or e.EmpLastNm like @Like or e.EmpFirstNm like @Like)
                        group by x.TranNumber
                        order by min(x.TrnDate) desc, x.TranNumber desc
                        limit 50";
        var data = await _sql.FetchData<TranrecallModel, dynamic>(sql, new { Mode = mode, Like = like }, conn);
        return data?.ToList() ?? new();
    }

    public async Task _04Approval(int? id, string? schema, string? conn)
    {
        await _sql.ExecuteCmd<dynamic>($"Delete from {schema}.Tranrecallapproval where Id = @Id", new { Id = id }, conn);
    }
}
