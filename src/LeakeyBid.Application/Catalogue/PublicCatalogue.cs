namespace LeakeyBid.Application.Catalogue;

public sealed record PublicMake(short Id, string Name);
public sealed record PublicModel(int Id, short MakeId, string Name);
public sealed record PublicListing(Guid ListingId, string Make, string Model, short? Year, decimal? PriceGuideMin, decimal? PriceGuideMax, string? Yard, string? Runs, string? Transmission, DateTimeOffset? CloseAt);
public sealed record PublicSearchQuery(short? MakeId, int? ModelId, short? YearFrom, short? YearTo, decimal? PriceFrom, decimal? PriceTo, string? YardCode, string? Runs, string? Transmission, string? Sort, int Limit = 24);
public sealed record PublicSearchResponse(IReadOnlyList<PublicListing> Items, IReadOnlyDictionary<string, int> Facets, int Total);

public interface IPublicCatalogueRepository
{
    Task<IReadOnlyList<PublicMake>> GetMakesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<PublicModel>> GetModelsAsync(short makeId, CancellationToken cancellationToken);
    Task<PublicSearchResponse> SearchAsync(PublicSearchQuery query, CancellationToken cancellationToken);
}
