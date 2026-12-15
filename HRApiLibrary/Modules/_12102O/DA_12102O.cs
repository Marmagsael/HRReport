using HRApiLibrary.DataAccess._90_Utils.Interface;

namespace HRApiLibrary.Modules._12102O;

public class DA_12102O : IDA_12102O
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public DA_12102O(I_90_001_MySqlDataAccess sql) { _sql = sql; }

    // -- kind : I = punch in, O = punch out; PunchInDate is the key of the punch row --
    public async Task _01Photo(string? schema, int? empmasId, DateTime? punchInDate, string kind, byte[] photo, string? conn)
    {
        string sql = $@"insert into {schema}.AttPunchPhotos (EmpmasId, PunchInDate, Kind, Photo, CapturedAt)
                        values (@EmpmasId, @PunchInDate, @Kind, @Photo, now())
                        on duplicate key update Photo = values(Photo), CapturedAt = values(CapturedAt)";
        await _sql.ExecuteCmd(sql, new { EmpmasId = empmasId, PunchInDate = punchInDate, Kind = kind, Photo = photo }, conn);
    }

    // -- a punch without a photo (no camera, camera in use or blocked) is marked for review --
    public async Task _03ForReview(string? schema, int? empmasId, DateTime? punchInDate, string? conn)
    {
        string sql = $"update {schema}.AttPunches1 set ForReview = 1 where EmpmasId = @EmpmasId and PunchInDate = @PunchInDate";
        await _sql.ExecuteCmd(sql, new { EmpmasId = empmasId, PunchInDate = punchInDate }, conn);
    }

    public async Task _03FaceDist(string? schema, int? empmasId, DateTime? punchInDate, string kind, double? dist, string? conn)
    {
        string col = kind == "I" ? "FaceDistIn" : "FaceDistOut";
        string sql = $"update {schema}.AttPunches1 set {col} = @Dist where EmpmasId = @EmpmasId and PunchInDate = @PunchInDate";
        await _sql.ExecuteCmd(sql, new { Dist = dist, EmpmasId = empmasId, PunchInDate = punchInDate }, conn);
    }
}

public interface IDA_12102O
{
    Task _01Photo(string? schema, int? empmasId, DateTime? punchInDate, string kind, byte[] photo, string? conn);
    Task _03ForReview(string? schema, int? empmasId, DateTime? punchInDate, string? conn);
    Task _03FaceDist(string? schema, int? empmasId, DateTime? punchInDate, string kind, double? dist, string? conn);
}
