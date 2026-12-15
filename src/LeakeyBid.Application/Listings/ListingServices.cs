namespace LeakeyBid.Application.Listings;

public sealed record ConsignorDraft(string Name, string Type, string? ContactName, string? Phone, string? StatementEmail);
public sealed record ImportRowResult(int RowNumber, string Status, IReadOnlyList<string> Errors);

public interface IMediaStorage
{
    Task<string> SaveAsync(Stream content, string extension, CancellationToken cancellationToken);
    Task<Stream> OpenReadAsync(string storageKey, CancellationToken cancellationToken);
}

public interface IImportChecker
{
    IReadOnlyList<ImportRowResult> Check(IEnumerable<string> csvLines);
}
