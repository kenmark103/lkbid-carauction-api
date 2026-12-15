using System.Text;
using LeakeyBid.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Xunit;

public sealed class CryptoTests
{
    [Fact]
    public void Hash_and_encryption_are_not_plaintext_operations()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Security:EncryptionKey"] = Convert.ToBase64String(new byte[32]),
            ["Security:HmacPepper"] = Convert.ToBase64String(new byte[32])
        }).Build();
        var protector = new SensitiveDataProtector(configuration);
        var encrypted = protector.Encrypt(Encoding.UTF8.GetBytes("12345678"));
        Assert.NotEqual(Encoding.UTF8.GetBytes("12345678"), encrypted);
        Assert.NotEqual(protector.Hmac("12345678"), protector.Hmac("87654321"));
    }
}
