using LeakeyBid.Infrastructure.Http;
using LeakeyBid.Application.Catalogue;
using LeakeyBid.Application.Identity;
using LeakeyBid.Application.Approvals;
using LeakeyBid.Application.Auctions;
using LeakeyBid.Application.Payments;
using LeakeyBid.Application.Bidding;
using LeakeyBid.Application.Sales;
using LeakeyBid.Infrastructure.Security;
using System.Security.Cryptography;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();
builder.Services.AddLeakeyBidHttpInfrastructure(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSignalR();
var app = builder.Build();
app.UseMiddleware<ProblemDetailsMiddleware>();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapHealthChecks("/health");
app.MapGet("/api/v1/makes", async (IPublicCatalogueRepository repository, CancellationToken ct) => Results.Ok(await repository.GetMakesAsync(ct)));
app.MapGet("/api/v1/models", async (short makeId, IPublicCatalogueRepository repository, CancellationToken ct) => Results.Ok(await repository.GetModelsAsync(makeId, ct)));
app.MapGet("/api/v1/search/listings", async (HttpRequest request, IPublicCatalogueRepository repository, CancellationToken ct) =>
{
    var query = new PublicSearchQuery(
        Parse<short>(request.Query["makeId"].ToString()), Parse<int>(request.Query["modelId"].ToString()), Parse<short>(request.Query["yearFrom"].ToString()), Parse<short>(request.Query["yearTo"].ToString()),
        Parse<decimal>(request.Query["priceFrom"].ToString()), Parse<decimal>(request.Query["priceTo"].ToString()), request.Query["yardCode"].ToString(), request.Query["runs"].ToString(), request.Query["transmission"].ToString(), request.Query["sort"].ToString(), Parse<int>(request.Query["limit"].ToString()) ?? 24);
    return Results.Ok(await repository.SearchAsync(query, ct));
});
app.MapPost("/api/v1/auth/register", async (RegisterBidderCommand command, IIdentityRepository repository, SensitiveDataProtector protector, CancellationToken ct) =>
{
    var normalizedId = command.IdNumber.Trim();
    var profile = await repository.RegisterBidderAsync(command, protector.Encrypt(System.Text.Encoding.UTF8.GetBytes(normalizedId)), protector.Hmac(normalizedId), normalizedId.Length >= 4 ? normalizedId[^4..] : normalizedId, ct);
    return Results.Created($"/api/v1/bidders/{profile.Id}", profile);
});
app.MapPost("/api/v1/auth/otp", async (OtpRequest request, IIdentityRepository repository, CancellationToken ct) =>
{
    var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString(System.Globalization.CultureInfo.InvariantCulture);
    var challengeId = await repository.IssueOtpAsync(request.MobileE164, request.Purpose, request.BidderId, code, ct);
    return Results.Ok(new { challengeId });
});
app.MapPost("/api/v1/auth/otp/{id:guid}/verify", async (Guid id, OtpVerifyRequest request, IIdentityRepository repository, CancellationToken ct) => Results.Ok(new { status = await repository.VerifyOtpAsync(id, request.Code, ct) }));
app.MapGet("/api/v1/settings", async (IPublicSettingsRepository repository, CancellationToken ct) => Results.Ok(await repository.CurrentSettingsAsync(ct)));
app.MapGet("/api/v1/terms/current", async (IPublicSettingsRepository repository, CancellationToken ct) => Results.Ok(await repository.CurrentTermsAsync(ct)));
app.MapGet("/api/v1/faqs", async (IPublicSettingsRepository repository, CancellationToken ct) => Results.Ok(await repository.PublishedFaqsAsync(ct)));
app.MapPost("/api/v1/viewings", async (ViewingBookingCommand command, IViewingRepository repository, CancellationToken ct) => Results.Ok(await repository.BookAsync(command, ct)));
app.MapPost("/api/v1/deposits", async (CreateDepositCommand command, HttpRequest request, IPaymentRepository repository, CancellationToken ct) =>
{
    var key = request.GetRequiredIdempotencyKey();
    return Results.Ok(await repository.CreateDepositAsync(command with { IdempotencyKey = key }, ct));
});
app.MapPost("/api/v1/lots/{lotId:guid}/bids", async (Guid lotId, PlaceBidRequest request, HttpRequest http, IBidRepository repository, CancellationToken ct) =>
{
    var key = http.GetRequiredIdempotencyKey();
    var command = new PlaceBidCommand(lotId, request.BidderId, request.Amount, key, request.ClientSentAt, http.Headers.UserAgent.ToString(), request.DeviceId, request.Fast);
    return Results.Ok(await repository.PlaceAsync(command, http.HttpContext.Connection.RemoteIpAddress?.ToString(), request.BidderId, ct));
});
app.MapHub<BidHub>("/hubs/bids");
app.MapGet("/api/v1/sales/{saleId:guid}/outstanding", async (Guid saleId, ISalesRepository repository, CancellationToken ct) => Results.Ok(new { amount = await repository.OutstandingAsync(saleId, ct) }));
app.Run();

static T? Parse<T>(string? value) where T : struct => T.TryParse(value, out var result) ? result : null;
internal sealed record OtpRequest(string MobileE164, string Purpose, Guid? BidderId);
internal sealed record OtpVerifyRequest(string Code);
internal sealed record PlaceBidRequest(Guid BidderId, decimal Amount, DateTimeOffset? ClientSentAt, Guid? DeviceId, bool Fast);
