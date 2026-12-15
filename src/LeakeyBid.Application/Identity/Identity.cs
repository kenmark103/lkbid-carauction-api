namespace LeakeyBid.Application.Identity;

public sealed record RegisterBidderCommand(string FullName, string Email, string MobileE164, string IdType, string IdNumber, string IdCountry);
public sealed record BidderProfile(Guid Id, int BidderNumber, string FullName, string? Email, string MobileE164, string Status);
public sealed record OtpChallenge(Guid Id);
public sealed record OtpVerification(string Status, string? AccessToken);

public interface IIdentityRepository
{
    Task<BidderProfile> RegisterBidderAsync(RegisterBidderCommand command, byte[] encryptedId, string idHash, string idLast4, CancellationToken cancellationToken);
    Task<Guid> IssueOtpAsync(string mobile, string purpose, Guid? bidderId, string code, CancellationToken cancellationToken);
    Task<string> VerifyOtpAsync(Guid challengeId, string code, CancellationToken cancellationToken);
}
