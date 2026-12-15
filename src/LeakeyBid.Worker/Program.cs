using LeakeyBid.Infrastructure.Http;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();
builder.Services.AddLeakeyBidHttpInfrastructure(builder.Configuration);
builder.Services.AddHostedService<HealthWorker>();
var app = builder.Build();
app.MapHealthChecks("/health");
await app.RunAsync();

internal sealed class HealthWorker : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken) => Task.Delay(Timeout.Infinite, stoppingToken);
}
