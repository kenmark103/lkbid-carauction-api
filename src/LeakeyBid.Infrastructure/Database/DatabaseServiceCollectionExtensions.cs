using LeakeyBid.Application.Infrastructure;
using LeakeyBid.Application.Catalogue;
using LeakeyBid.Infrastructure.Catalogue;
using LeakeyBid.Application.Identity;
using LeakeyBid.Infrastructure.Identity;
using LeakeyBid.Infrastructure.Security;
using LeakeyBid.Application.Approvals;
using LeakeyBid.Infrastructure.Approvals;
using LeakeyBid.Application.Listings;
using LeakeyBid.Infrastructure.Listings;
using LeakeyBid.Application.Auctions;
using LeakeyBid.Infrastructure.Auctions;
using LeakeyBid.Application.Payments;
using LeakeyBid.Infrastructure.Payments;
using LeakeyBid.Application.Bidding;
using LeakeyBid.Infrastructure.Bidding;
using LeakeyBid.Application.Sales;
using LeakeyBid.Infrastructure.Sales;
using LeakeyBid.Application.Refunds;
using LeakeyBid.Infrastructure.Refunds;
using LeakeyBid.Application.Operations;
using LeakeyBid.Infrastructure.Operations;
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
        services.AddScoped<IIdentityRepository, IdentityRepository>();
        services.AddSingleton<SensitiveDataProtector>();
        services.AddSingleton<Argon2idPasswordHasher>();
        services.AddScoped<IApprovalRepository, ApprovalRepository>();
        services.AddScoped<IPublicSettingsRepository, PublicSettingsRepository>();
        services.AddSingleton<IMediaStorage, LocalMediaStorage>();
        services.AddSingleton<IImportChecker, CsvImportChecker>();
        services.AddScoped<IViewingRepository, ViewingRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddSingleton<IMpesaClient, FakeMpesaClient>();
        services.AddScoped<IBidRepository, BidRepository>();
        services.AddScoped<ISalesRepository, SalesRepository>();
        services.AddScoped<IRefundRepository, RefundRepository>();
        services.AddSingleton<IPayoutProvider, FakePayoutProvider>();
        services.AddSingleton<INotificationSender, NoopNotificationSender>();
        services.AddScoped<IAuditRepository, AuditRepository>();
        services.AddScoped<ApprovalService>();
        services.AddScoped<Func<Guid, CancellationToken, Task<IDbSession>>>(provider =>
            async (actor, cancellationToken) => await NpgsqlDbSession.OpenAsync(provider.GetRequiredService<NpgsqlDataSource>(), actor, cancellationToken));
        return services;
    }
}
