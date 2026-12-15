namespace LeakeyBid.Application.Bidding;

public sealed record PlaceBidCommand(Guid LotId, Guid BidderId, decimal Amount, string IdempotencyKey, DateTimeOffset? ClientSentAt, string? UserAgent, Guid? DeviceId, bool Fast);
public sealed record BidOutcome(long BidId, bool Accepted, string? Reason, decimal? HighAmount, DateTimeOffset? CloseAt);
public interface IBidRepository
{
    Task<BidOutcome> PlaceAsync(PlaceBidCommand command, string? ip, Guid actor, CancellationToken cancellationToken);
}

public sealed class BidService(IBidRepository repository)
{
    public Task<BidOutcome> PlaceAsync(PlaceBidCommand command, string? ip, CancellationToken cancellationToken) => repository.PlaceAsync(command, ip, command.BidderId, cancellationToken);
}
