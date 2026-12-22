using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._90_Utils;
using System.Data;

namespace HRApiLibrary.DataAccess._90_Utils;

public class MainmenuDataAccess : IMainmenuDataAccess
{

    private readonly I_90_001_MySqlDataAccess _sql;
    public MainmenuDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<List<MainmenuModel?>?> _02(string? schema, string? conn)
    {
        var sql = $@"select  Id, Type, IdParent, Indent, Icon, DispText, Action, Odr, IsCommercialUse, CoTypeCode from {schema}.Menu order by Odr, Id";
        var data = await _sql.FetchData<MainmenuModel?, dynamic>(sql, new { }, conn);
        return data;
    }

    // -- CoTypeCode 'ALL' = for every company; 'NOTSEC' = every company except Security Agency; otherwise only for the companies of that type (UsersCompany.CoTypeCode) --
    public async Task<List<MainmenuModel?>?> _02(string? schema, string? coTypeCode, string? conn)
    {
        var sql = $@"select  Id, Type, IdParent, Indent, Icon, DispText, Action, Odr, IsCommercialUse, CoTypeCode from {schema}.Menu where CoTypeCode = 'ALL' or CoTypeCode = @CoTypeCode or (CoTypeCode = 'NOTSEC' and @CoTypeCode <> 'SEC') order by Odr, Id";
        var data = await _sql.FetchData<MainmenuModel?, dynamic>(sql, new { CoTypeCode = coTypeCode ?? "" }, conn);
        if (coTypeCode == "SEC")
            foreach (var m in (data ?? []).Where(m => m?.Action?.Trim() == "14/2053"))
                m!.DispText = "Client Entry";
        return data;
    }
}


public interface IMainmenuDataAccess
{
    Task<List<MainmenuModel?>?> _02(string? schema, string? conn);
    Task<List<MainmenuModel?>?> _02(string? schema, string? coTypeCode, string? conn);
}