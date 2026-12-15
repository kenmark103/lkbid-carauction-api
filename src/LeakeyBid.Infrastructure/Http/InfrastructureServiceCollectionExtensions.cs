using System.Threading.RateLimiting;
using LeakeyBid.Infrastructure.Database;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LeakeyBid.Infrastructure.Http;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddLeakeyBidHttpInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddLeakeyBidDatabase(configuration);
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddAuthorization();
        services.AddRateLimiter(options => options.AddPolicy("api", context => RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 120, Window = TimeSpan.FromMinutes(1) })));
        return services;
    }
}
