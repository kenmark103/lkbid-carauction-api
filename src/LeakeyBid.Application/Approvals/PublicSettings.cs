namespace LeakeyBid.Application.Approvals;

public interface IPublicSettingsRepository
{
    Task<object?> CurrentSettingsAsync(CancellationToken cancellationToken);
    Task<object?> CurrentTermsAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<object>> PublishedFaqsAsync(CancellationToken cancellationToken);
}
