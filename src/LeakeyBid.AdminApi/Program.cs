using LeakeyBid.Infrastructure.Http;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();
builder.Services.AddLeakeyBidHttpInfrastructure(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
var app = builder.Build();
app.UseMiddleware<ProblemDetailsMiddleware>();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapHealthChecks("/health");
app.Run();
