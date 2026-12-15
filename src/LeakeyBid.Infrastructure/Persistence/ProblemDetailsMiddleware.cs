using System.Text.Json;
using Npgsql;

namespace LeakeyBid.Infrastructure.Persistence;

public sealed class ProblemDetailsMiddleware(RequestDelegate next, ILogger<ProblemDetailsMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try { await next(context); }
        catch (Exception exception)
        {
            var problem = exception switch
            {
                InvalidOperationException => (400, "invalid_request", "Invalid request"),
                PostgresException { SqlState: "23505" } => (409, "duplicate", "Conflict"),
                PostgresException { SqlState: "42501" } => (500, "database_permission_denied", "Database permission denied"),
                _ => (500, "internal_error", "Unexpected error")
            };
            if (problem.Item1 >= 500) logger.LogError(exception, "Request failed with {ErrorCode}", problem.Item2);
            context.Response.StatusCode = problem.Item1;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new { type = $"https://errors.leakeybid.local/{problem.Item2}", title = problem.Item3, status = problem.Item1, code = problem.Item2, traceId = context.TraceIdentifier }));
        }
    }
}
