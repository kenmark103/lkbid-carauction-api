namespace LeakeyBid.PublicApi.Contracts;

public sealed record PublicSettingsResponse(int VersionNo, string Status, DateOnly? EffectiveFrom, short LotsPerDeposit, decimal MpesaLimit, decimal PremiumRate, decimal VatRate, decimal FirstPaymentPct, short FirstPaymentHours, short BalanceDays);
public sealed record PublicTermsResponse(int VersionNo, string? SummaryForBidders, DateOnly? EffectiveFrom, bool MustAcceptBeforeBid, DateTimeOffset? PublishedAt);
public sealed record PublicFaqResponse(string Topic, string Question, string Answer, short? SortOrder);
