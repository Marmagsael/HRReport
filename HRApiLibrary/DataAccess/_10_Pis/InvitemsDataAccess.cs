using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class InvitemsDataAccess : IInvitemsDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public InvitemsDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<InvitemsModel?> _01(InvitemsModel m, string? schema, string? conn)
    {
        string? sql = $@"insert into {schema}.InvItems (itemcode, itemname, barcode, sku, InvCategoryId, InvTypeId, InvUsageId, InvMakeId, InvModelId, uom, ReorderLvl, lifespan, stock, minStock, MonitorInv) values (@itemcode, @itemname, @barcode, @sku, @InvCategoryId, @InvTypeId, @InvUsageId, @InvMakeId, @InvModelId, @uom, @ReorderLvl, @lifespan, @stock, @minStock, @MonitorInv)";
        await _sql.ExecuteCmd<dynamic>(sql, m, conn);

        sql = $@"select * from {schema}.InvItems where Id = (select @@IDENTITY)";
        var res = await _sql.FetchData<InvitemsModel?, dynamic>(sql, new { }, conn);
        return res?.FirstOrDefault();
    }

    public async Task<List<InvitemsModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select * from {schema}.InvItems order by Id";
        var data = await _sql.FetchData<InvitemsModel, dynamic>(sql, new { }, conn);
        return data ?? new List<InvitemsModel>();
    }

    public async Task<(List<InvitemsModel> Rows, int Total)> _02Page(string? term, int skip, int take, string? schema, string? conn)
    {
        string? where = "(@Term = '' or itemcode like concat('%', @Term, '%') or itemname like concat('%', @Term, '%'))";
        var p = new { Term = term?.Trim() ?? "" };
        var rows = await _sql.FetchData<InvitemsModel, dynamic>($"select * from {schema}.InvItems where {where} order by itemname limit {skip}, {take}", p, conn);
        var cnt = await _sql.FetchData<int, dynamic>($"select count(*) from {schema}.InvItems where {where}", p, conn);
        return (rows ?? new List<InvitemsModel>(), cnt?.FirstOrDefault() ?? 0);
    }

    public async Task<List<InvitemsModel>> _02ByIds(List<int> ids, string? schema, string? conn)
    {
        if (ids == null || ids.Count == 0) return new List<InvitemsModel>();
        var data = await _sql.FetchData<InvitemsModel, dynamic>($"select * from {schema}.InvItems where Id in @Ids", new { Ids = ids }, conn);
        return data ?? new List<InvitemsModel>();
    }

    public async Task<InvitemsModel?> _02ById(int? id, string? schema, string? conn)
    {
        string? sql = $@"select * from {schema}.InvItems where Id = @Id";
        var data = await _sql.FetchData<InvitemsModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<InvitemsModel?> _03(int? id, InvitemsModel m, string? schema, string? conn)
    {
        m.Id = id;
        string? sql = $@"update {schema}.InvItems set itemcode = @itemcode, itemname = @itemname, barcode = @barcode, sku = @sku, InvCategoryId = @InvCategoryId, InvTypeId = @InvTypeId, InvUsageId = @InvUsageId, InvMakeId = @InvMakeId, InvModelId = @InvModelId, uom = @uom, ReorderLvl = @ReorderLvl, lifespan = @lifespan, stock = @stock, minStock = @minStock, MonitorInv = @MonitorInv where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, m, conn);
        return await _02ById(id, schema, conn);
    }

    public async Task _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"delete from {schema}.InvItems where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);
    }
}

public interface IInvitemsDataAccess
{
    Task<InvitemsModel?> _01(InvitemsModel m, string? schema, string? conn);
    Task<List<InvitemsModel>> _02(string? schema, string? conn);
    Task<(List<InvitemsModel> Rows, int Total)> _02Page(string? term, int skip, int take, string? schema, string? conn);
    Task<List<InvitemsModel>> _02ByIds(List<int> ids, string? schema, string? conn);
    Task<InvitemsModel?> _02ById(int? id, string? schema, string? conn);
    Task<InvitemsModel?> _03(int? id, InvitemsModel m, string? schema, string? conn);
    Task _04(int? id, string? schema, string? conn);
}
