using LeakeyBid.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddHealthChecks();
builder.Services.AddLeakeyBidInfrastructure(builder.Configuration);
builder.Services.AddHostedService<HealthWorker>();
var app = builder.Build();
app.MapControllers();
await app.RunAsync();

internal sealed class HealthWorker : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken) => Task.Delay(Timeout.Infinite, stoppingToken);
}
