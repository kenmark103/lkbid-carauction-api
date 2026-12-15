namespace LeakeyBid.Application.Approvals;

public sealed class PublicSettingsService(IPublicSettingsRepository repository)
{
    public Task<PublicSettings?> CurrentSettingsAsync(CancellationToken cancellationToken) => repository.CurrentSettingsAsync(cancellationToken);
    public Task<PublicTerms?> CurrentTermsAsync(CancellationToken cancellationToken) => repository.CurrentTermsAsync(cancellationToken);
    public Task<IReadOnlyList<PublicFaq>> PublishedFaqsAsync(CancellationToken cancellationToken) => repository.PublishedFaqsAsync(cancellationToken);
}
