namespace HRApiLibrary.Models._10_Pis;

public class EmpDtrHdrModel
{
    public long      Id            { get; set; }
    public string?   Trn           { get; set; }
    public int       PayrollGrpId  { get; set; }
    public DateTime  AttStart      { get; set; }
    public DateTime  AttEnd        { get; set; }
    public string?   Status        { get; set; } = "O";
    public string?   ProcessedBy   { get; set; }
    public DateTime? ProcessedAt   { get; set; }
    public string?   LockedBy      { get; set; }
    public DateTime? LockedAt      { get; set; }
    public DateTime? PushedAt      { get; set; }
    public int       EmpCount      { get; set; }

    public string?   GroupCode     { get; set; }
    public string?   GroupName     { get; set; }

    public bool IsLocked => Status == "L";
}
