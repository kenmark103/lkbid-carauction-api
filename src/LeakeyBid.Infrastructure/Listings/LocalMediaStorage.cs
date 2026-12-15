using System.Security.Cryptography;
using LeakeyBid.Application.Listings;

namespace LeakeyBid.Infrastructure.Listings;

public sealed class LocalMediaStorage(IConfiguration configuration) : IMediaStorage
{
    private readonly string _root = configuration["Media:Root"] ?? Path.Combine(AppContext.BaseDirectory, "media");

    public async Task<string> SaveAsync(Stream content, string extension, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(_root);
        var key = $"{Guid.NewGuid():N}{Path.GetExtension(extension).ToLowerInvariant()}";
        await using var output = File.Create(Path.Combine(_root, key));
        await content.CopyToAsync(output, cancellationToken);
        return key;
    }

    public Task<Stream> OpenReadAsync(string storageKey, CancellationToken cancellationToken)
    {
        var safeKey = Path.GetFileName(storageKey);
        Stream stream = File.OpenRead(Path.Combine(_root, safeKey));
        return Task.FromResult(stream);
    }
}
