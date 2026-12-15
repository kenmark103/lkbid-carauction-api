namespace LeakeyBid.Application.Identity;

public sealed record RegisterBidderCommand(string FullName, string Email, string MobileE164, string IdType, string IdNumber, string IdCountry);
public sealed record BidderProfile(Guid Id, int BidderNumber, string FullName, string? Email, string MobileE164, string Status);
public sealed record OtpChallenge(Guid Id);
public sealed record OtpVerificationResult(string Status, Guid? BidderId);
public sealed record OtpVerification(string Status, string? AccessToken);
public interface IAccessTokenIssuer
{
    string Issue(Guid bidderId);
}

public interface IIdentityRepository
{
    Task<BidderProfile> RegisterBidderAsync(RegisterBidderCommand command, byte[] encryptedId, string idHash, string idLast4, CancellationToken cancellationToken);
    Task<Guid> IssueOtpAsync(string mobile, string purpose, Guid? bidderId, string code, CancellationToken cancellationToken);
    Task<OtpVerificationResult> VerifyOtpAsync(Guid challengeId, string code, CancellationToken cancellationToken);
}

public sealed class BidderService(IIdentityRepository repository, SensitiveIdentityData sensitiveData, IAccessTokenIssuer tokenIssuer)
{
    public Task<BidderProfile> RegisterAsync(RegisterBidderCommand command, CancellationToken cancellationToken)
    {
        var id = command.IdNumber.Trim();
        if (id.Length < 4) throw new InvalidOperationException("id_number_too_short");
        return repository.RegisterBidderAsync(command, sensitiveData.Encrypt(id), sensitiveData.Hmac(id), id[^4..], cancellationToken);
    }

    public Task<Guid> IssueOtpAsync(string mobile, string purpose, Guid? bidderId, CancellationToken cancellationToken)
    {
        var code = System.Security.Cryptography.RandomNumberGenerator.GetInt32(100000, 1000000).ToString(System.Globalization.CultureInfo.InvariantCulture);
        return repository.IssueOtpAsync(mobile, purpose, bidderId, code, cancellationToken);
    }

    public async Task<OtpVerification> VerifyOtpAsync(Guid challengeId, string code, CancellationToken cancellationToken)
    {
        var result = await repository.VerifyOtpAsync(challengeId, code, cancellationToken);
        return new OtpVerification(result.Status, result.Status == "ok" && result.BidderId is Guid bidder ? tokenIssuer.Issue(bidder) : null);
    }
}

public interface SensitiveIdentityData
{
    byte[] Encrypt(string value);
    string Hmac(string value);
}
