using LeakeyBid.Infrastructure.Http;
using LeakeyBid.Application.Payments;
using System.Security.Cryptography;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();
builder.Services.AddLeakeyBidHttpInfrastructure(builder.Configuration);
builder.Services.AddHostedService<HealthWorker>();
var app = builder.Build();
app.MapHealthChecks("/health");
app.MapPost("/callbacks/mpesa", async (MpesaCallback callback, HttpRequest request, IPaymentRepository repository, IConfiguration configuration, CancellationToken ct) =>
{
    var expected = configuration["Daraja:CallbackToken"] ?? throw new InvalidOperationException("Daraja:CallbackToken is required.");
    var supplied = request.Headers["X-Callback-Token"].ToString();
    if (!CryptographicOperations.FixedTimeEquals(System.Text.Encoding.UTF8.GetBytes(expected), System.Text.Encoding.UTF8.GetBytes(supplied))) return Results.Unauthorized();
    var paymentId = await repository.ConfirmMpesaAsync(callback, Guid.Empty, ct);
    return Results.Ok(new { paymentId });
});
await app.RunAsync();

internal sealed class HealthWorker : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken) => Task.Delay(Timeout.Infinite, stoppingToken);
}
