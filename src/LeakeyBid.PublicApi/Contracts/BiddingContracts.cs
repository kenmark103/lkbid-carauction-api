namespace LeakeyBid.PublicApi.Contracts;

public sealed record PlaceBidRequest(Guid BidderId, decimal Amount, DateTimeOffset? ClientSentAt, Guid? DeviceId, bool Fast);
public sealed record BidResponse(long BidId, bool Accepted, string? Reason, decimal? HighAmount, DateTimeOffset? CloseAt);
