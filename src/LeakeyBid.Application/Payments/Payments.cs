namespace LeakeyBid.Application.Payments;

public sealed record CreateDepositCommand(Guid BidderId, Guid AuctionId, Guid? TierId, decimal Amount, short LotsCovered, string Method, string IdempotencyKey);
public sealed record DepositCreated(Guid DepositId, Guid PaymentIntentId, decimal Amount, string Status);
public sealed record MpesaCallback(Guid PaymentIntentId, string Receipt, string CheckoutRequestId, string Msisdn, decimal Amount, string RawJson);
public interface IPaymentRepository
{
    Task<DepositCreated> CreateDepositAsync(CreateDepositCommand command, CancellationToken cancellationToken);
    Task<Guid> ConfirmMpesaAsync(MpesaCallback callback, Guid actor, CancellationToken cancellationToken);
    Task<decimal> DepositAvailableAsync(Guid depositId, CancellationToken cancellationToken);
}

public sealed class PaymentService(IPaymentRepository repository)
{
    public Task<DepositCreated> CreateDepositAsync(CreateDepositCommand command, CancellationToken cancellationToken) => repository.CreateDepositAsync(command, cancellationToken);
    public Task<Guid> ConfirmMpesaAsync(MpesaCallback callback, Guid actor, CancellationToken cancellationToken) => repository.ConfirmMpesaAsync(callback, actor, cancellationToken);
}

public interface IMpesaClient
{
    Task<string> StartStkPushAsync(string msisdn, decimal amount, string reference, CancellationToken cancellationToken);
}

public sealed class FakeMpesaClient : IMpesaClient
{
    public Task<string> StartStkPushAsync(string msisdn, decimal amount, string reference, CancellationToken cancellationToken) => Task.FromResult($"FAKE-{Guid.NewGuid():N}");
}
