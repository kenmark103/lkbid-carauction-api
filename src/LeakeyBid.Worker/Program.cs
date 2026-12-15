using LeakeyBid.Infrastructure.Http;
using LeakeyBid.Application.Payments;
using System.Security.Cryptography;
using LeakeyBid.Application.Sales;
using LeakeyBid.Application.Refunds;
using LeakeyBid.Application.Operations;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();
builder.Services.AddLeakeyBidHttpInfrastructure(builder.Configuration);
builder.Services.AddHostedService<HealthWorker>();
var app = builder.Build();
app.MapHealthChecks("/health");
app.MapPost("/callbacks/mpesa", async (MpesaCallback callback, HttpRequest request, IPaymentRepository repository, IConfiguration configuration, CancellationToken ct) =>
{
    var expected = configuration["Daraja:CallbackToken"] ?? throw new InvalidOperationException("Daraja:CallbackToken is required.");
    var supplied = request.Headers["X-Callback-Token"].ToString();
    if (!CryptographicOperations.FixedTimeEquals(System.Text.Encoding.UTF8.GetBytes(expected), System.Text.Encoding.UTF8.GetBytes(supplied))) return Results.Unauthorized();
    var paymentId = await repository.ConfirmMpesaAsync(callback, Guid.Empty, ct);
    return Results.Ok(new { paymentId });
});
app.MapPost("/internal/auctions/{auctionId:guid}/finish", async (Guid auctionId, ISalesRepository repository, CancellationToken ct) => Results.Ok(new { status = await repository.FinishAuctionAsync(auctionId, Guid.Empty, ct) }));
app.MapPost("/internal/refunds", async (RefundRequest request, IRefundRepository repository, CancellationToken ct) => Results.Ok(new { id = await repository.CreateAsync(request.DepositId, request.IdempotencyKey, Guid.Empty, ct) }));
app.MapPost("/internal/refunds/{refundId:guid}/start", async (Guid refundId, IRefundRepository repository, CancellationToken ct) => Results.Ok(new { attemptId = await repository.StartPayoutAsync(refundId, Guid.Empty, ct) }));
app.MapPost("/internal/refund-attempts/{attemptId:guid}/result", async (Guid attemptId, PayoutResultRequest request, IRefundRepository repository, CancellationToken ct) => { await repository.RecordResultAsync(new PayoutResultCommand(attemptId, request.Result, request.Code, request.Confirmed), Guid.Empty, ct); return Results.Ok(); });
app.MapPost("/internal/audit/seal", async (IAuditRepository repository, CancellationToken ct) => Results.Ok(new { id = await repository.SealBatchAsync(Guid.Empty, ct) }));
app.MapGet("/internal/audit/verify", async (IAuditRepository repository, CancellationToken ct) => Results.Ok(await repository.VerifyAsync(ct)));
app.MapPost("/internal/bidders/{bidderId:guid}/anonymise", async (Guid bidderId, IAuditRepository repository, CancellationToken ct) => { await repository.AnonymiseBidderAsync(bidderId, Guid.Empty, ct); return Results.Ok(); });
await app.RunAsync();

internal sealed record RefundRequest(Guid DepositId, string IdempotencyKey);
internal sealed record PayoutResultRequest(string Result, string? Code, bool Confirmed);

internal sealed class HealthWorker : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken) => Task.Delay(Timeout.Infinite, stoppingToken);
}
