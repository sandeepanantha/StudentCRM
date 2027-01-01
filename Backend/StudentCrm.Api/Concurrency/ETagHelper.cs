namespace StudentCrm.Api.Concurrency;

/// <summary>Strong ETags derived from the optimistic-concurrency Version.
/// Format: quoted version, e.g. "2". Accepts weak (W/"2") and bare values
/// on If-Match parsing.</summary>
public static class ETagHelper
{
    public static string Format(long version) => $"\"{version}\"";

    public static long? Parse(string? header)
    {
        if (string.IsNullOrWhiteSpace(header)) return null;
        var value = header.Trim().TrimStart('W', 'w').Trim();
        if (value.StartsWith('"') && value.EndsWith('"'))
            value = value.Trim('"');
        return long.TryParse(value, out var version) ? version : null;
    }
}
