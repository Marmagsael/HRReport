using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis.Interface;

public interface ITranrecallDataAccess
{
    Task<TranrecallModel?> _01Approval(TranrecallModel m, string? schema, string? conn);
    Task<TranrecallModel?> _01Tran(TranrecallModel m, string? schema, string? conn);
    Task _01History(TranrecallhistoryModel h, string? schema, string? conn);
    Task<List<TranrecallModel>> _02ApprovalByTrn(string? trnNumber, string? schema, string? conn);
    Task<List<TranrecallModel>> _02Approvals(string? schema, string? conn);
    Task<TranrecallModel?> _02ApprovalByEmpmasId(int? empmasId, string? schema, string? conn);
    Task _03Approval(int? id, TranrecallModel m, string? schema, string? conn);
    Task _04Approval(int? id, string? schema, string? conn);
    Task _04ApprovalByTrn(string? trnNumber, string? schema, string? conn);
    Task<List<TranrecallModel>> _02TranByTrn(string? trnNumber, string? schema, string? conn);
    Task<List<TranrecallModel>> _02Transactions(string? text, string? mode, string? schema, string? conn);
}
