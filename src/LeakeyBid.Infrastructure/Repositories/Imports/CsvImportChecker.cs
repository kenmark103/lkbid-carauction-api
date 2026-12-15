using LeakeyBid.Application.Listings;

namespace LeakeyBid.Infrastructure.Repositories.Imports;

public sealed class CsvImportChecker : IImportChecker
{
    public IReadOnlyList<ImportRowResult> Check(IEnumerable<string> csvLines)
    {
        var rows = new List<ImportRowResult>();
        foreach (var (line, index) in csvLines.Skip(1).Select((line, index) => (line, index + 2)))
        {
            var errors = string.IsNullOrWhiteSpace(line) ? new[] { "empty_row" } : Array.Empty<string>();
            rows.Add(new ImportRowResult(index, errors.Length == 0 ? "ready" : "error", errors));
        }
        return rows;
    }
}
