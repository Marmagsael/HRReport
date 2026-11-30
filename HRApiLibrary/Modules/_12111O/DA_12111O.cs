using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Modules._2308O;
using MySql.Data.MySqlClient;

namespace HRApiLibrary.Modules._12111O;

// -- FoxPro notice.scx : the letters of floating employees (notice + floatnotice) --
public class DA_12111O : IDA_12111O
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public DA_12111O(I_90_001_MySqlDataAccess sql) { _sql = sql; }

    const string NoticeColumns = @"trim(control_no) ControlNo, trim(ifnull(empnumber, '')) EmpNumber, trim(ifnull(`from`, '')) `From`, trim(ifnull(cc, '')) Cc,
                                   `date` NoticeDate, trim(ifnull(subj, '')) Subject, ifnull(msg, '') Message";

    public async Task<M12111_Notice?> _02Notice(string controlNo, string opis, string conn)
        => (await _sql.FetchLegacy<M12111_Notice, dynamic>($"select {NoticeColumns} from {opis}.notice where control_no = @No", new { No = (controlNo ?? "").Trim() }, conn)).FirstOrDefault();

    // -- the control number of the n-th letter ("" = not yet issued) --
    public async Task<string> _02LetterNo(string empNumber, int letter, string opis, string conn)
    {
        var n = Letter(letter);
        return (await _sql.FetchLegacy<string, dynamic>($"select trim(d{n}no) from {opis}.floatnotice where trim(empnumber) = @Emp and date{n} > '1900-01-01' limit 1",
            new { Emp = empNumber.Trim() }, conn)).FirstOrDefault() ?? "";
    }

    // -- control no. = yy-mm + 3-digit sequence of that month --
    public async Task<string> _01Notice(M12111_Notice m, int letter, string opis, string conn)
    {
        var n = Letter(letter);
        var prefix = m.NoticeDate!.Value.ToString("yy'-'MM");

        for (var attempt = 1; ; attempt++)
        {
            var max = (await _sql.FetchLegacy<string, dynamic>($"select max(trim(control_no)) from {opis}.notice where left(trim(control_no), 5) = @P", new { P = prefix }, conn)).FirstOrDefault();
            var next = (max != null && max.Length >= 3 && int.TryParse(max[^3..], out var last) ? last : 0) + 1;
            if (next > 999) throw new InvalidOperationException($"No more control numbers for {prefix}.");
            m.ControlNo = prefix + next.ToString("000");

            try
            {
                await _sql.ExecuteLegacyCmd<dynamic>($@"insert into {opis}.notice (control_no, empnumber, `from`, cc, `date`, subj, msg)
                                                        values (@ControlNo, @EmpNumber, @From, @Cc, @NoticeDate, @Subject, @Message)", m, conn);
                break;
            }
            catch (MySqlException ex) when (ex.Number == 1062 && attempt < 3) { }     // -- another user took the number --
        }

        await _sql.ExecuteLegacyCmd<dynamic>($@"insert into {opis}.floatnotice (transno, empnumber, date{n}, d{n}no) values (@ControlNo, @EmpNumber, @NoticeDate, @ControlNo)
                                                on duplicate key update date{n} = @NoticeDate, d{n}no = @ControlNo", m, conn);
        return m.ControlNo;
    }

    // -- signatories : ofstaff4 signs "Very truly yours", ofstaff3 signs "Approved by" --
    public async Task<List<M2308_Signatory>> _02Signatories(int table, string opis, string conn)
        => await _sql.FetchLegacy<M2308_Signatory, dynamic>($"select staff_id StaffId, trim(staff_nm) StaffNm, trim(staff_pos) StaffPos, defa Defa from {opis}.{Table(table)} order by staff_nm", new { }, conn) ?? [];

    public async Task _01Signatory(int table, M2308_Signatory m, string opis, string conn)
    {
        var t = Table(table);
        if (m.Defa == 1) await _sql.ExecuteLegacyCmd<dynamic>($"update {opis}.{t} set defa = 0", new { }, conn);
        if (m.StaffId > 0)
            await _sql.ExecuteLegacyCmd<dynamic>($"update {opis}.{t} set staff_nm = @StaffNm, staff_pos = @StaffPos, defa = @Defa where staff_id = @StaffId", m, conn);
        else
            await _sql.ExecuteLegacyCmd<dynamic>($"insert into {opis}.{t} (staff_nm, staff_pos, defa) values (@StaffNm, @StaffPos, @Defa)", m, conn);
    }

    public async Task _04Signatory(int table, int id, string opis, string conn)
        => await _sql.ExecuteLegacyCmd<dynamic>($"delete from {opis}.{Table(table)} where staff_id = @Id", new { Id = id }, conn);

    static int Letter(int n) => n is >= 1 and <= 4 ? n : throw new ArgumentOutOfRangeException(nameof(n));

    static string Table(int t) => t is 3 or 4 ? $"ofstaff{t}" : throw new ArgumentOutOfRangeException(nameof(t));
}

public interface IDA_12111O
{
    Task<M12111_Notice?> _02Notice(string controlNo, string opis, string conn);
    Task<string> _02LetterNo(string empNumber, int letter, string opis, string conn);
    Task<string> _01Notice(M12111_Notice m, int letter, string opis, string conn);
    Task<List<M2308_Signatory>> _02Signatories(int table, string opis, string conn);
    Task _01Signatory(int table, M2308_Signatory m, string opis, string conn);
    Task _04Signatory(int table, int id, string opis, string conn);
}

public class M12111_Notice
{
    public string       ControlNo   { get; set; } = "";
    public string       EmpNumber   { get; set; } = "";
    public string       From        { get; set; } = "";
    public string       Cc          { get; set; } = "";
    public DateTime?    NoticeDate  { get; set; }
    public string       Subject     { get; set; } = "";
    public string       Message     { get; set; } = "";
}
