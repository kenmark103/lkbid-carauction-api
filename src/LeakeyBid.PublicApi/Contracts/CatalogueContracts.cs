namespace LeakeyBid.PublicApi.Contracts;

public sealed record MakeResponse(short Id, string Name);
public sealed record ModelResponse(int Id, short MakeId, string Name);
public sealed record ListingCardResponse(Guid ListingId, string Make, string Model, short? Year, decimal? PriceGuideMin, decimal? PriceGuideMax, string? Yard, string? Runs, string? Transmission, DateTimeOffset? CloseAt);
public sealed record SearchResponse(IReadOnlyList<ListingCardResponse> Items, IReadOnlyDictionary<string, int> Facets, int Total);
