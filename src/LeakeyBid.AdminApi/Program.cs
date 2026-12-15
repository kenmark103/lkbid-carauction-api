using LeakeyBid.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddHealthChecks();
builder.Services.AddLeakeyBidInfrastructure(builder.Configuration);
var app = builder.Build();
app.UseMiddleware<LeakeyBid.Infrastructure.Persistence.ProblemDetailsMiddleware>();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
