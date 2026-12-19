using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class InvitemstagsDataAccess : IInvitemstagsDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public InvitemstagsDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<InvitemstagsModel?> _01(InvitemstagsModel m, string? schema, string? conn)
    {
        string? sql = $@"insert into {schema}.InvItemsTags (InvItemId, InvTagsId) values (@InvItemId, @InvTagsId)";
        await _sql.ExecuteCmd<dynamic>(sql, m, conn);

        sql = $@"select * from {schema}.InvItemsTags where Id = (select @@IDENTITY)";
        var res = await _sql.FetchData<InvitemstagsModel?, dynamic>(sql, new { }, conn);
        return res?.FirstOrDefault();
    }

    public async Task<List<InvitemstagsModel>> _02(string? schema, string? conn)
    {
        string? sql = $@"select * from {schema}.InvItemsTags order by Id";
        var data = await _sql.FetchData<InvitemstagsModel, dynamic>(sql, new { }, conn);
        return data ?? new List<InvitemstagsModel>();
    }

    public async Task<InvitemstagsModel?> _02ById(int? id, string? schema, string? conn)
    {
        string? sql = $@"select * from {schema}.InvItemsTags where Id = @Id";
        var data = await _sql.FetchData<InvitemstagsModel?, dynamic>(sql, new { Id = id }, conn);
        return data?.FirstOrDefault();
    }

    public async Task<List<InvitemstagsModel>> _02ByParent(int? parentId, string? schema, string? conn)
    {
        string? sql = $@"select * from {schema}.InvItemsTags where InvItemId = @ParentId order by Id";
        var data = await _sql.FetchData<InvitemstagsModel, dynamic>(sql, new { ParentId = parentId }, conn);
        return data ?? new List<InvitemstagsModel>();
    }

    public async Task<InvitemstagsModel?> _03(int? id, InvitemstagsModel m, string? schema, string? conn)
    {
        m.Id = id;
        string? sql = $@"update {schema}.InvItemsTags set InvItemId = @InvItemId, InvTagsId = @InvTagsId where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, m, conn);
        return await _02ById(id, schema, conn);
    }

    public async Task _04(int? id, string? schema, string? conn)
    {
        string? sql = $@"delete from {schema}.InvItemsTags where Id = @Id";
        await _sql.ExecuteCmd<dynamic>(sql, new { Id = id }, conn);
    }
}

public interface IInvitemstagsDataAccess
{
    Task<InvitemstagsModel?> _01(InvitemstagsModel m, string? schema, string? conn);
    Task<List<InvitemstagsModel>> _02(string? schema, string? conn);
    Task<InvitemstagsModel?> _02ById(int? id, string? schema, string? conn);
    Task<List<InvitemstagsModel>> _02ByParent(int? parentId, string? schema, string? conn);
    Task<InvitemstagsModel?> _03(int? id, InvitemstagsModel m, string? schema, string? conn);
    Task _04(int? id, string? schema, string? conn);
}
