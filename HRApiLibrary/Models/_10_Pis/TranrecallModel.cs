namespace HRApiLibrary.Models._10_Pis;

public class TranrecallModel
{
    public int?      Id             { get; set; } = 0;
    public int?      IdEmpmas       { get; set; } = 0;
    public string?   EmpNumber      { get; set; } = string.Empty;
    public string?   TranNumber     { get; set; } = string.Empty;
    public string?   Mode           { get; set; } = string.Empty;
    public DateTime? TrnDate        { get; set; }
    public DateTime? ReportOn       { get; set; }
    public int?      IdDeployment   { get; set; } = 0;
    public string?   Reason         { get; set; } = string.Empty;
    public int?      Prep_ById      { get; set; } = 0;

    public string?   Fullname       { get; set; } = string.Empty;
    public string?   DeploymentName { get; set; } = string.Empty;
    public int?      EmpCount       { get; set; } = 0;
    public string?   Status         { get; set; } = string.Empty;
}

public class TranrecallhistoryModel
{
    public int?      Id               { get; set; }
    public string?   TranNumber       { get; set; } = string.Empty;
    public DateTime  Date             { get; set; }
    public int?      UserId           { get; set; }
    public string?   Status           { get; set; } = string.Empty;
    public int?      ApproverId       { get; set; }
    public string?   ApproverRemarks  { get; set; } = string.Empty;
}
