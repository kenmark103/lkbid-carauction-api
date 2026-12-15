namespace LeakeyBid.Application.Listings;

public sealed record ConsignorDraft(string Name, string Type, string? ContactName, string? Phone, string? StatementEmail);
public sealed record ListingDraft(Guid VehicleId, Guid ConsignorId, Guid YardId, string? ConsignorReference, string SaleReason, string? Runs, decimal? PriceGuideMin, decimal? PriceGuideMax, Guid ActorId);
public sealed record ImportRowResult(int RowNumber, string Status, IReadOnlyList<string> Errors);

public interface IListingRepository
{
    Task<Guid> CreateConsignorAsync(ConsignorDraft draft, Guid actor, CancellationToken cancellationToken);
    Task<Guid> CreateDraftAsync(ListingDraft draft, CancellationToken cancellationToken);
}

public sealed class ListingService(IListingRepository repository)
{
    public Task<Guid> CreateConsignorAsync(ConsignorDraft draft, Guid actor, CancellationToken cancellationToken) => repository.CreateConsignorAsync(draft, actor, cancellationToken);
    public Task<Guid> CreateDraftAsync(ListingDraft draft, CancellationToken cancellationToken) => repository.CreateDraftAsync(draft, cancellationToken);
}

public interface IMediaStorage
{
    Task<string> SaveAsync(Stream content, string extension, CancellationToken cancellationToken);
    Task<Stream> OpenReadAsync(string storageKey, CancellationToken cancellationToken);
}

public interface IImportChecker
{
    IReadOnlyList<ImportRowResult> Check(IEnumerable<string> csvLines);
}
