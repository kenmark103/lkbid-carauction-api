using LeakeyBid.Application.Catalogue;

namespace LeakeyBid.PublicApi.Contracts;

public sealed class CatalogueSearchRequest
{
    public short? MakeId { get; init; }
    public int? ModelId { get; init; }
    public short? YearFrom { get; init; }
    public short? YearTo { get; init; }
    public decimal? PriceFrom { get; init; }
    public decimal? PriceTo { get; init; }
    public string? YardCode { get; init; }
    public string? Runs { get; init; }
    public string? Transmission { get; init; }
    public string? Sort { get; init; }
    public int Limit { get; init; } = 24;

    public PublicSearchQuery ToQuery() => new(MakeId, ModelId, YearFrom, YearTo, PriceFrom, PriceTo, YardCode, Runs, Transmission, Sort, Limit);
}
