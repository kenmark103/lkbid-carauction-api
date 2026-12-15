namespace LeakeyBid.PublicApi.Contracts;

public sealed record CreateDepositRequest(Guid BidderId, Guid AuctionId, Guid? TierId, decimal Amount, short LotsCovered, string Method);
public sealed record DepositResponse(Guid DepositId, Guid PaymentIntentId, decimal Amount, string Status);
