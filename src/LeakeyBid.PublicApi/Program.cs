using LeakeyBid.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddHealthChecks();
builder.Services.AddLeakeyBidInfrastructure(builder.Configuration);
builder.Services.AddSignalR();
var app = builder.Build();
app.UseMiddleware<LeakeyBid.Infrastructure.Persistence.ProblemDetailsMiddleware>();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<BidHub>("/hubs/bids");
app.Run();
