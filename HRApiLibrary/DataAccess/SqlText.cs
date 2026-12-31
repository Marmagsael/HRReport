public static class SqlText
{
    // LAST_INSERT_ID() / @@IDENTITY belong to one connection : the insert and the read-back have to be sent in one call
    public static string Then(string? command, string query) => $"{command?.TrimEnd().TrimEnd(';')};\n{query}";
}
