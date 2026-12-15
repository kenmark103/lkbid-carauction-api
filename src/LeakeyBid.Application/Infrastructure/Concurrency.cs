namespace LeakeyBid.Application.Infrastructure;

public static class Concurrency
{
    public static bool Matches(int expectedRowVersion, int actualRowVersion) => expectedRowVersion == actualRowVersion;

    public static int ParseIfMatch(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new InvalidOperationException("If-Match is required.");
        var unquoted = value.Trim().Trim('"');
        return int.TryParse(unquoted, out var version) && version > 0
            ? version
            : throw new InvalidOperationException("If-Match must contain a positive row_version.");
    }
}
