using LeakeyBid.Application.Identity;
using LeakeyBid.PublicApi.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace LeakeyBid.PublicApi.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class IdentityController(BidderService service) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<BidderResponse>> Register(RegisterBidderRequest request, CancellationToken cancellationToken)
    {
        var profile = await service.RegisterAsync(new RegisterBidderCommand(request.FullName, request.Email, request.MobileE164, request.IdType, request.IdNumber, request.IdCountry), cancellationToken);
        return Created($"/api/v1/bidders/{profile.Id}", new BidderResponse(profile.Id, profile.BidderNumber, profile.FullName, profile.Email, profile.MobileE164, profile.Status));
    }

    [HttpPost("otp")]
    public async Task<ActionResult<OtpResponse>> IssueOtp(IssueOtpRequest request, CancellationToken cancellationToken) => Ok(new OtpResponse(await service.IssueOtpAsync(request.MobileE164, request.Purpose, request.BidderId, cancellationToken)));

    [HttpPost("otp/{id:guid}/verify")]
    public async Task<ActionResult<OtpVerificationResponse>> Verify(Guid id, VerifyOtpRequest request, CancellationToken cancellationToken)
    {
        var result = await service.VerifyOtpAsync(id, request.Code, cancellationToken);
        return Ok(new OtpVerificationResponse(result.Status, result.AccessToken));
    }
}
