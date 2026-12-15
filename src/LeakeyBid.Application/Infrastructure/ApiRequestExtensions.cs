namespace LeakeyBid.Application.Infrastructure;

public static class ApiRequestExtensions
{
    public static string GetRequiredIdempotencyKey(this HttpRequest request)
    {
        if (!request.Headers.TryGetValue("Idempotency-Key", out var value) || string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException("Idempotency-Key is required.");

        return value.ToString();
    }

    public static string? GetIfMatch(this HttpRequest request) =>
        request.Headers.TryGetValue("If-Match", out var value) ? value.ToString() : null;

    public static string ToEtag(int rowVersion) => $"\"{rowVersion}\"";
}
