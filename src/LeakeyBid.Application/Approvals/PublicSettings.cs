namespace LeakeyBid.Application.Approvals;

public interface IPublicSettingsRepository
{
    Task<PublicSettings?> CurrentSettingsAsync(CancellationToken cancellationToken);
    Task<PublicTerms?> CurrentTermsAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<PublicFaq>> PublishedFaqsAsync(CancellationToken cancellationToken);
}

public sealed record PublicSettings(int VersionNo, string Status, DateOnly? EffectiveFrom, short LotsPerDeposit, decimal MpesaLimit, decimal PremiumRate, decimal VatRate, decimal FirstPaymentPct, short FirstPaymentHours, short BalanceDays);
public sealed record PublicTerms(int VersionNo, string? SummaryForBidders, DateOnly? EffectiveFrom, bool MustAcceptBeforeBid, DateTimeOffset? PublishedAt);
public sealed record PublicFaq(string Topic, string Question, string Answer, short? SortOrder);
