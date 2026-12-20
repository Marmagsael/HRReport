namespace HRApiLibrary.DataAccess._10_Pis;

public static class InvKinds
{
    public const string Issuance = "I";
    public const string Accountability = "A";

    public static string Norm(string? docType) => docType == Accountability ? Accountability : Issuance;

    public static string ItemFilter(string? schema, string alias, bool accountable)
    {
        var inList = $"{alias}.InvTypeId in (select Id from {schema}.InvType where trim(Code) in ('SEXPD', 'NEXPD'))";
        return accountable ? inList : $"not ({alias}.InvTypeId is not null and {inList})";
    }
}
