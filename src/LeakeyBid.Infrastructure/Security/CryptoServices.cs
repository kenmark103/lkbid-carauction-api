using System.Security.Cryptography;
using Konscious.Security.Cryptography;

namespace LeakeyBid.Infrastructure.Security;

public sealed class SensitiveDataProtector(IConfiguration configuration) : SensitiveIdentityData
{
    private readonly byte[] _key = Convert.FromBase64String(configuration["Security:EncryptionKey"] ?? throw new InvalidOperationException("Security:EncryptionKey is required."));
    private readonly byte[] _pepper = Convert.FromBase64String(configuration["Security:HmacPepper"] ?? throw new InvalidOperationException("Security:HmacPepper is required."));

    public byte[] Encrypt(ReadOnlySpan<byte> plaintext)
    {
        var nonce = RandomNumberGenerator.GetBytes(12);
        var ciphertext = new byte[plaintext.Length];
        var tag = new byte[16];
        using var aes = new AesGcm(_key, tag.Length);
        aes.Encrypt(nonce, plaintext, ciphertext, tag);
        return [1, .. nonce, .. tag, .. ciphertext];
    }

    public byte[] Encrypt(string value) => Encrypt(System.Text.Encoding.UTF8.GetBytes(value));

    public string Hmac(string value)
    {
        using var hmac = new HMACSHA256(_pepper);
        return Convert.ToHexString(hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(value))).ToLowerInvariant();
    }
}

public sealed class Argon2idPasswordHasher
{
    public async Task<string> HashAsync(string password, CancellationToken cancellationToken)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var argon = new Argon2id(System.Text.Encoding.UTF8.GetBytes(password)) { Salt = salt, DegreeOfParallelism = 2, Iterations = 3, MemorySize = 65536 };
        var hash = await argon.GetBytesAsync(32);
        return $"argon2id$v=19$m=65536,t=3,p=2${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }
}
