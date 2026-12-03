using HRApiLibrary.DataAccess._90_Utils.Interface;

namespace HRApiLibrary.Modules._102O;

// -- 13T/102 : clients tagged under a payroll group (OPay payrollgrp_client); membership stays in OPis deprec.PayrollgrpId --
public class DA_102O : IDA_102O
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public DA_102O(I_90_001_MySqlDataAccess sql) { _sql = sql; }

    private static string Name(string e) => $"concat(trim(ifnull({e}.emplastnm, '')), ', ', trim(ifnull({e}.empfirstnm, '')), ' ', trim(ifnull({e}.empmidnm, '')))";

    // -- separated and no longer in payroll : not pulled into a group (both flags come from empstat) --
    private const string Employed = "not (ifnull(s.isresigned, '0') = '1' and ifnull(s.isInPayroll, 0) = 0)";

    private static string ClientName(string opis, string col) => $"ifnull((select trim(c.clname) from {opis}.client c where c.clnumber = {col} limit 1), {col})";

    public async Task<List<M102_Client>> _02GroupClients(int groupId, string opis, string opay, string conn)
    {
        string sql = $@"select trim(pc.ClNumber) ClNumber, {ClientName(opis, "pc.ClNumber")} ClName,
                               (select count(*) from {opis}.deprec d join {opis}.empmas e on e.empnumber = d.EmpNumber
                                 where d.PayrollgrpId = pc.PayrollgrpId and e.client_ = pc.ClNumber) Members
                        from {opay}.payrollgrp_client pc where pc.PayrollgrpId = @Id order by ClName";
        return await _sql.FetchLegacy<M102_Client, dynamic>(sql, new { Id = groupId }, conn) ?? [];
    }

    // -- members whose client is not one of the group's clients (added one by one, or moved out of a client) --
    private static string Others(string opis, string opay) =>
        $@"from {opis}.deprec d left join {opis}.empmas e on e.empnumber = d.EmpNumber
           where d.PayrollgrpId = @Id
             and not exists (select 1 from {opay}.payrollgrp_client pc where pc.PayrollgrpId = d.PayrollgrpId and pc.ClNumber = e.client_)";

    public async Task<int> _02OtherCount(int groupId, string opis, string opay, string conn)
        => (await _sql.FetchLegacy<int, dynamic>($"select count(*) {Others(opis, opay)}", new { Id = groupId }, conn) ?? []).FirstOrDefault();

    // -- clNumber null = the members outside the group's clients --
    public async Task<List<M102_Member>> _02Members(int groupId, string? clNumber, string opis, string opay, string conn)
    {
        string from = clNumber != null
            ? $"from {opis}.deprec d join {opis}.empmas e on e.empnumber = d.EmpNumber where d.PayrollgrpId = @Id and e.client_ = @Cl"
            : Others(opis, opay);
        string sql = $@"select trim(d.EmpNumber) EmpNumber, {Name("e")} EmpName,
                               if(trim(ifnull(e.client_, '')) = '', '', {ClientName(opis, "e.client_")}) ClName
                        {from} order by e.emplastnm, e.empfirstnm";
        return await _sql.FetchLegacy<M102_Member, dynamic>(sql, new { Id = groupId, Cl = clNumber }, conn) ?? [];
    }

    // -- active clients not yet under any payroll group --
    public async Task<List<M102_Client>> _02AvailableClients(string opis, string opay, string conn)
    {
        string sql = $@"select trim(c.clnumber) ClNumber, max(trim(c.clname)) ClName,
                               (select count(*) from {opis}.empmas e left join {opis}.empstat s on s.code = e.empstat_
                                 where e.client_ = c.clnumber and {Employed}) Members
                        from {opis}.client c
                        where c.status = 'Active' and trim(c.clnumber) <> ''
                          and not exists (select 1 from {opay}.payrollgrp_client pc join {opay}.payrollgrp g on g.Id = pc.PayrollgrpId where pc.ClNumber = c.clnumber)
                        group by c.clnumber order by ClName";
        return await _sql.FetchLegacy<M102_Client, dynamic>(sql, new { }, conn) ?? [];
    }

    // -- every active client with its details and the payroll group it is under now (blank = none) --
    public async Task<List<M102_ClientRow>> _02AllClients(string opis, string opay, string conn)
    {
        string d(string col) => $"ifnull(date_format(max(c.{col}), '%Y-%m-%d'), '')";
        string sql = $@"select trim(c.clnumber) ClNumber, max(trim(c.clname)) ClName,
                               max(trim(ifnull(c.status, ''))) Status, max(trim(ifnull(c.tin, ''))) Tin,
                               max(trim(ifnull(c.addr1, ''))) Addr1, max(trim(ifnull(c.addr2, ''))) Addr2,
                               max(trim(ifnull(c.contact, ''))) Contact, max(trim(ifnull(c.tel1, ''))) Tel,
                               max(trim(ifnull(c.region, ''))) Region, max(trim(ifnull(c.payprd, ''))) PayPrd,
                               {d("contStart")} ContStart, {d("contEnd")} ContEnd, {d("ContExp")} ContExp,
                               max(ifnull(c.rate, 0)) Rate, max(ifnull(c.billrate, 0)) BillRate, max(ifnull(c.MinRate, 0)) MinRate,
                               max(ifnull(c.MealAllow, 0)) MealAllow, max(ifnull(c.otrate, 0)) OtRate, max(ifnull(c.nd_rate, 0)) NdRate,
                               max(trim(ifnull(c.Remarks, ''))) Remarks,
                               (select count(*) from {opis}.empmas e left join {opis}.empstat s on s.code = e.empstat_
                                 where e.client_ = c.clnumber and {Employed}) Members,
                               ifnull((select g.Id from {opay}.payrollgrp_client pc join {opay}.payrollgrp g on g.Id = pc.PayrollgrpId where pc.ClNumber = c.clnumber limit 1), 0) GroupId,
                               ifnull((select g.Name from {opay}.payrollgrp_client pc join {opay}.payrollgrp g on g.Id = pc.PayrollgrpId where pc.ClNumber = c.clnumber limit 1), '') GroupName
                        from {opis}.client c
                        where c.status = 'Active' and trim(c.clnumber) <> ''
                        group by c.clnumber order by ClName";
        return await _sql.FetchLegacy<M102_ClientRow, dynamic>(sql, new { }, conn) ?? [];
    }

    // -- employees of the client who are now in a different payroll group --
    public async Task<int> _02CountInOtherGroup(int groupId, string clNumber, string opis, string conn)
    {
        string sql = $@"select count(*) from {opis}.empmas e left join {opis}.empstat s on s.code = e.empstat_
                        join {opis}.deprec d on d.EmpNumber = e.empnumber
                        where e.client_ = @Cl and {Employed} and d.PayrollgrpId > 0 and d.PayrollgrpId <> @Id";
        return (await _sql.FetchLegacy<int, dynamic>(sql, new { Id = groupId, Cl = clNumber }, conn) ?? []).FirstOrDefault();
    }

    public async Task<List<M102_Moved>> _01TagClient(int groupId, string clNumber, string opis, string opay, string conn)
    {
        await _sql.ExecuteLegacyCmd<dynamic>($@"insert into {opay}.payrollgrp_client (PayrollgrpId, ClNumber) values (@Id, @Cl)
                                                on duplicate key update PayrollgrpId = @Id", new { Id = groupId, Cl = clNumber }, conn);
        return await _03Sync(opis, opay, conn);
    }

    public async Task<List<M102_Moved>> _04UntagClient(int groupId, string clNumber, string opis, string opay, string conn)
    {
        var p = new { Id = groupId, Cl = clNumber };
        string join = $"{opis}.deprec d join {opis}.empmas e on e.empnumber = d.EmpNumber";
        var removed = await _sql.FetchLegacy<M102_Moved, dynamic>($"select trim(d.EmpNumber) EmpNumber, 0 PayrollgrpId from {join} where d.PayrollgrpId = @Id and e.client_ = @Cl", p, conn) ?? [];
        await _sql.ExecuteLegacyCmd<dynamic>($"update {join} set d.PayrollgrpId = 0 where d.PayrollgrpId = @Id and e.client_ = @Cl", p, conn);
        await _sql.ExecuteLegacyCmd<dynamic>($"delete from {opay}.payrollgrp_client where PayrollgrpId = @Id and ClNumber = @Cl", p, conn);
        return removed;
    }

    // -- puts every employee of a tagged client in that client's group; empNumber = one employee only --
    public async Task<List<M102_Moved>> _03Sync(string opis, string opay, string conn, string? empNumber = null)
    {
        string from = $@"from {opay}.payrollgrp_client pc
                         join {opay}.payrollgrp g on g.Id = pc.PayrollgrpId
                         join {opis}.empmas e on e.client_ = pc.ClNumber
                         left join {opis}.empstat s on s.code = e.empstat_
                         left join {opis}.deprec d on d.EmpNumber = e.empnumber
                         where {Employed} and ifnull(d.PayrollgrpId, 0) <> pc.PayrollgrpId
                           and (@Emp = '' or trim(e.empnumber) = @Emp)";
        var p = new { Emp = (empNumber ?? "").Trim() };
        var moved = await _sql.FetchLegacy<M102_Moved, dynamic>($"select trim(e.empnumber) EmpNumber, pc.PayrollgrpId {from}", p, conn) ?? [];

        foreach (var m in moved)
            await _sql.ExecuteLegacyCmd<dynamic>($@"insert into {opis}.deprec (EmpNumber, PayrollgrpId) values (@EmpNumber, @PayrollgrpId)
                                                    on duplicate key update PayrollgrpId = @PayrollgrpId", m, conn);
        return moved;
    }
}

public interface IDA_102O
{
    Task<List<M102_Client>> _02GroupClients(int groupId, string opis, string opay, string conn);
    Task<int> _02OtherCount(int groupId, string opis, string opay, string conn);
    Task<List<M102_Member>> _02Members(int groupId, string? clNumber, string opis, string opay, string conn);
    Task<List<M102_Client>> _02AvailableClients(string opis, string opay, string conn);
    Task<List<M102_ClientRow>> _02AllClients(string opis, string opay, string conn);
    Task<int> _02CountInOtherGroup(int groupId, string clNumber, string opis, string conn);
    Task<List<M102_Moved>> _01TagClient(int groupId, string clNumber, string opis, string opay, string conn);
    Task<List<M102_Moved>> _04UntagClient(int groupId, string clNumber, string opis, string opay, string conn);
    Task<List<M102_Moved>> _03Sync(string opis, string opay, string conn, string? empNumber = null);
}

public class M102_Client
{
    public string ClNumber { get; set; } = "";
    public string ClName { get; set; } = "";
    public int Members { get; set; }
    public bool IsOthers { get; set; }
    public string Display => $"{ClName} ({Members})";
}

public class M102_ClientRow
{
    public string ClNumber  { get; set; } = "";
    public string ClName    { get; set; } = "";
    public string Status    { get; set; } = "";
    public string Tin       { get; set; } = "";
    public string Addr1     { get; set; } = "";
    public string Addr2     { get; set; } = "";
    public string Contact   { get; set; } = "";
    public string Tel       { get; set; } = "";
    public string Region    { get; set; } = "";
    public string PayPrd    { get; set; } = "";
    public string ContStart { get; set; } = "";
    public string ContEnd   { get; set; } = "";
    public string ContExp   { get; set; } = "";
    public double Rate      { get; set; }
    public double BillRate  { get; set; }
    public double MinRate   { get; set; }
    public double MealAllow { get; set; }
    public double OtRate    { get; set; }
    public double NdRate    { get; set; }
    public string Remarks   { get; set; } = "";
    public int    Members   { get; set; }
    public int    GroupId   { get; set; }
    public string GroupName { get; set; } = "";

    public string Address => string.Join(" ", new[] { Addr1, Addr2 }.Where(x => !string.IsNullOrWhiteSpace(x)));
}

public class M102_Member { public string EmpNumber { get; set; } = ""; public string EmpName { get; set; } = ""; public string ClName { get; set; } = ""; }
public class M102_Moved { public string EmpNumber { get; set; } = ""; public int PayrollgrpId { get; set; } }
