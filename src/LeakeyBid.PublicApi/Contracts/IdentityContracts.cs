namespace LeakeyBid.PublicApi.Contracts;

public sealed record RegisterBidderRequest(string FullName, string Email, string MobileE164, string IdType, string IdNumber, string IdCountry);
public sealed record IssueOtpRequest(string MobileE164, string Purpose, Guid? BidderId);
public sealed record VerifyOtpRequest(string Code);
public sealed record BidderResponse(Guid Id, int BidderNumber, string FullName, string? Email, string MobileE164, string Status);
public sealed record OtpResponse(Guid ChallengeId);
public sealed record OtpVerificationResponse(string Status, string? AccessToken);
