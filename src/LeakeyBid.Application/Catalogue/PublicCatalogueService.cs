namespace LeakeyBid.Application.Catalogue;

public sealed class PublicCatalogueService(IPublicCatalogueRepository repository)
{
    public Task<IReadOnlyList<PublicMake>> GetMakesAsync(CancellationToken cancellationToken) => repository.GetMakesAsync(cancellationToken);
    public Task<IReadOnlyList<PublicModel>> GetModelsAsync(short makeId, CancellationToken cancellationToken) => repository.GetModelsAsync(makeId, cancellationToken);
    public Task<PublicSearchResponse> SearchAsync(PublicSearchQuery query, CancellationToken cancellationToken) => repository.SearchAsync(query, cancellationToken);
}
