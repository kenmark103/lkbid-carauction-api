using LeakeyBid.Application.Abstractions;
using LeakeyBid.Application.Catalogue;
using LeakeyBid.Infrastructure.Repositories.Catalogue;
using LeakeyBid.Application.Identity;
using LeakeyBid.Infrastructure.Repositories.Identity;
using LeakeyBid.Infrastructure.Security;
using LeakeyBid.Application.Approvals;
using LeakeyBid.Infrastructure.Repositories.Approvals;
using LeakeyBid.Application.Listings;
using LeakeyBid.Infrastructure.Repositories.Imports;
using LeakeyBid.Application.Auctions;
using LeakeyBid.Infrastructure.Repositories.Auctions;
using LeakeyBid.Application.Payments;
using LeakeyBid.Infrastructure.Repositories.Payments;
using LeakeyBid.Application.Bidding;
using LeakeyBid.Infrastructure.Repositories.Bidding;
using LeakeyBid.Application.Sales;
using LeakeyBid.Infrastructure.Repositories.Sales;
using LeakeyBid.Application.Refunds;
using LeakeyBid.Infrastructure.Repositories.Refunds;
using LeakeyBid.Application.Operations;
using LeakeyBid.Infrastructure.Repositories.Operations;
using LeakeyBid.Infrastructure.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace LeakeyBid.Infrastructure.Persistence;

public static class DatabaseServiceCollectionExtensions
{
    public static IServiceCollection AddLeakeyBidInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database")
            ?? throw new InvalidOperationException("ConnectionStrings:Database is required.");
        services.AddSingleton(NpgsqlDataSource.Create(connectionString));
        services.AddSingleton<IClock, SystemClock>();
        services.AddScoped<IPublicCatalogueRepository, PublicCatalogueRepository>();
        services.AddScoped<PublicCatalogueService>();
        services.AddScoped<IIdentityRepository, IdentityRepository>();
        services.AddScoped<BidderService>();
        services.AddSingleton<SensitiveIdentityData>(provider => provider.GetRequiredService<SensitiveDataProtector>());
        services.AddSingleton<IAccessTokenIssuer, JwtTokenIssuer>();
        services.AddSingleton<SensitiveDataProtector>();
        services.AddSingleton<Argon2idPasswordHasher>();
        services.AddScoped<IApprovalRepository, ApprovalRepository>();
        services.AddScoped<IPublicSettingsRepository, PublicSettingsRepository>();
        services.AddScoped<PublicSettingsService>();
        services.AddSingleton<IMediaStorage, LocalMediaStorage>();
        services.AddSingleton<IImportChecker, CsvImportChecker>();
        services.AddScoped<IListingRepository, ListingRepository>();
        services.AddScoped<ListingService>();
        services.AddScoped<IViewingRepository, ViewingRepository>();
        services.AddScoped<ViewingService>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<PaymentService>();
        services.AddSingleton<IMpesaClient, FakeMpesaClient>();
        services.AddScoped<IBidRepository, BidRepository>();
        services.AddScoped<BidService>();
        services.AddScoped<ISalesRepository, SalesRepository>();
        services.AddScoped<SalesService>();
        services.AddScoped<IRefundRepository, RefundRepository>();
        services.AddScoped<RefundService>();
        services.AddSingleton<IPayoutProvider, FakePayoutProvider>();
        services.AddSingleton<INotificationSender, NoopNotificationSender>();
        services.AddScoped<IAuditRepository, AuditRepository>();
        services.AddScoped<AuditService>();
        services.AddScoped<ApprovalService>();
        services.AddScoped<Func<Guid, CancellationToken, Task<IDbSession>>>(provider =>
            async (actor, cancellationToken) => await NpgsqlDbSession.OpenAsync(provider.GetRequiredService<NpgsqlDataSource>(), actor, cancellationToken));
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddAuthorization();
        services.AddRateLimiter(options => options.AddPolicy("api", context => RateLimitPartition.GetFixedWindowLimiter(context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ => new FixedWindowRateLimiterOptions { PermitLimit = 120, Window = TimeSpan.FromMinutes(1) })));
        return services;
    }
}
