using LeakeyBid.Application.Infrastructure;
using LeakeyBid.Application.Catalogue;
using LeakeyBid.Infrastructure.Catalogue;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace LeakeyBid.Infrastructure.Database;

public static class DatabaseServiceCollectionExtensions
{
    public static IServiceCollection AddLeakeyBidDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database")
            ?? throw new InvalidOperationException("ConnectionStrings:Database is required.");
        services.AddSingleton(NpgsqlDataSource.Create(connectionString));
        services.AddSingleton<IClock, SystemClock>();
        services.AddScoped<IPublicCatalogueRepository, PublicCatalogueRepository>();
        services.AddScoped<Func<Guid, CancellationToken, Task<IDbSession>>>(provider =>
            async (actor, cancellationToken) => await NpgsqlDbSession.OpenAsync(provider.GetRequiredService<NpgsqlDataSource>(), actor, cancellationToken));
        return services;
    }
}
