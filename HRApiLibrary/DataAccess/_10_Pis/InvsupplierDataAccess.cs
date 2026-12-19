using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class InvsupplierDataAccess : IInvsupplierDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public InvsupplierDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<InvsupplierModel?> _01(InvsupplierModel equip, string? schema, string? conn)
    {
        string? sql = $@"insert into {schema}.InvSupplier (Code, Name, Tin) values (trim(@Code), trim(@Name), trim(@Tin))";
        await _sql.ExecuteCmd<dynamic>(sql, equip, conn);

        sql = $@"select Id, trim(Code) Code, Name, Tin from {schema}.InvSupplier where trim(Code) = trim(@Code) order by Id desc limit 1";
        var res = await _sql.FetchData<InvsupplierModel?, dynamic>(sql, new { equip.Code }, conn);
        return res?.FirstOrDefault();
    }

    public async Task<List<InvsupplierModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name, Tin from {schema}.InvSupplier order by Name";
        var data = await _sql.FetchData<InvsupplierModel, dynamic>(sql, new { }, conn);
        return data ?? new List<InvsupplierModel>();
    }

    public async Task<InvsupplierModel?> _02ById(int? id, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name, Tin from {schema}.InvSupplier where Id = @Id";
        var data = await _sql.FetchData<InvsupplierModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<List<InvsupplierModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name, Tin from {schema}.InvSupplier
                         where trim(upper(Code)) = trim(upper(@Code)) or trim(upper(Name)) = trim(upper(@Name))";
        var data = await _sql.FetchData<InvsupplierModel, dynamic>(sql, new { Code = code, Name = name }, conn);
        return data ?? new List<InvsupplierModel>();
    }

    public async Task<List<InvsupplierModel>> _02Search(string? term, int take, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name, Tin from {schema}.InvSupplier
                         where @Term = '' or Code like concat('%', @Term, '%') or Name like concat('%', @Term, '%')
                         order by Name limit {take}";
        var data = await _sql.FetchData<InvsupplierModel, dynamic>(sql, new { Term = term?.Trim() ?? "" }, conn);
        return data ?? new List<InvsupplierModel>();
    }

    public async Task<(List<InvsupplierModel> Rows, int Total)> _02Page(string? term, int skip, int take, string? schema, string? conn)
    {
        string? sql = $@"select Id, trim(Code) Code, Name, Tin from {schema}.InvSupplier
                         where @Term = '' or Code like concat('%', @Term, '%') or Name like concat('%', @Term, '%')
                         order by Name limit {skip}, {take}";
        var rows = await _sql.FetchData<InvsupplierModel, dynamic>(sql, new { Term = term?.Trim() ?? "" }, conn);

        sql = $@"select count(*) from {schema}.InvSupplier
                 where @Term = '' or Code like concat('%', @Term, '%') or Name like concat('%', @Term, '%')";
        var cnt = await _sql.FetchData<int, dynamic>(sql, new { Term = term?.Trim() ?? "" }, conn);
        return (rows ?? new List<InvsupplierModel>(), cnt?.FirstOrDefault() ?? 0);
    }

    public async Task<InvsupplierModel?> _03(int? id, InvsupplierModel equip, string? schema, string? conn)
    {
        string? sql = $@"update {schema}.InvSupplier set Code = trim(@Code), Name = trim(@Name), Tin = trim(@Tin) where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id, equip.Code, equip.Name, equip.Tin }, conn);
        return await _02ById(id, schema, conn);
    }

    public async Task<InvsupplierModel?> _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"delete from {schema}.InvSupplier where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);
        return await _02ById(id, schema, conn);
    }
}

public interface IInvsupplierDataAccess
{
    Task<InvsupplierModel?> _01(InvsupplierModel equip, string? schema, string? conn);
    Task<List<InvsupplierModel>> _02(string? schema, string? conn);
    Task<InvsupplierModel?> _02ById(int? id, string? schema, string? conn);
    Task<List<InvsupplierModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn);
    Task<List<InvsupplierModel>> _02Search(string? term, int take, string? schema, string? conn);
    Task<(List<InvsupplierModel> Rows, int Total)> _02Page(string? term, int skip, int take, string? schema, string? conn);
    Task<InvsupplierModel?> _03(int? id, InvsupplierModel equip, string? schema, string? conn);
    Task<InvsupplierModel?> _04(int? id, string? schema, string? conn);
}
