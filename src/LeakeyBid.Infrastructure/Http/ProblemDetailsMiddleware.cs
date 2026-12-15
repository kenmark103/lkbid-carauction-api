using System.Text.Json;
using Npgsql;

namespace LeakeyBid.Infrastructure.Http;

public sealed class ProblemDetailsMiddleware(RequestDelegate next, ILogger<ProblemDetailsMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            var (status, code, title) = exception switch
            {
                InvalidOperationException => (StatusCodes.Status400BadRequest, "invalid_request", "Invalid request"),
                PostgresException { SqlState: "23505" } => (StatusCodes.Status409Conflict, "duplicate", "Conflict"),
                PostgresException { SqlState: "42501" } => (StatusCodes.Status500InternalServerError, "database_permission_denied", "Database permission denied"),
                _ => (StatusCodes.Status500InternalServerError, "internal_error", "Unexpected error")
            };

            if (status >= 500) logger.LogError(exception, "Request failed with {Code}", code);
            context.Response.StatusCode = status;
            context.Response.ContentType = "application/problem+json";
            var body = new { type = $"https://errors.leakeybid.local/{code}", title, status, code, traceId = context.TraceIdentifier };
            await context.Response.WriteAsync(JsonSerializer.Serialize(body));
        }
    }
}
