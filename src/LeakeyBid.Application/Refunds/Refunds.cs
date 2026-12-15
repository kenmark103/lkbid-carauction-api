namespace LeakeyBid.Application.Refunds;

public sealed record PayoutResultCommand(Guid AttemptId, string Result, string? Code, bool Confirmed);
public interface IRefundRepository
{
    Task<Guid> CreateAsync(Guid depositId, string idempotencyKey, Guid actor, CancellationToken cancellationToken);
    Task<Guid> StartPayoutAsync(Guid refundId, Guid actor, CancellationToken cancellationToken);
    Task RecordResultAsync(PayoutResultCommand command, Guid actor, CancellationToken cancellationToken);
}

public sealed class RefundService(IRefundRepository repository)
{
    public Task<Guid> CreateAsync(Guid depositId, string key, Guid actor, CancellationToken cancellationToken) => repository.CreateAsync(depositId, key, actor, cancellationToken);
    public Task<Guid> StartPayoutAsync(Guid refundId, Guid actor, CancellationToken cancellationToken) => repository.StartPayoutAsync(refundId, actor, cancellationToken);
    public Task RecordResultAsync(PayoutResultCommand command, Guid actor, CancellationToken cancellationToken) => repository.RecordResultAsync(command, actor, cancellationToken);
}

public interface IPayoutProvider
{
    Task<string> SendAsync(decimal amount, string destination, CancellationToken cancellationToken);
}

public sealed class FakePayoutProvider : IPayoutProvider
{
    public Task<string> SendAsync(decimal amount, string destination, CancellationToken cancellationToken) => Task.FromResult($"FAKE-PAYOUT-{Guid.NewGuid():N}");
}
