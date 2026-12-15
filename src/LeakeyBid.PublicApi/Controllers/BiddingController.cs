using LeakeyBid.Application.Abstractions;
using LeakeyBid.Application.Bidding;
using LeakeyBid.PublicApi.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace LeakeyBid.PublicApi.Controllers;

[ApiController]
[Route("api/v1/lots/{lotId:guid}/bids")]
public sealed class BiddingController(BidService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<BidResponse>> Place(Guid lotId, PlaceBidRequest request, CancellationToken cancellationToken)
    {
        var key = Request.GetRequiredIdempotencyKey();
        var result = await service.PlaceAsync(new PlaceBidCommand(lotId, request.BidderId, request.Amount, key, request.ClientSentAt, Request.Headers.UserAgent.ToString(), request.DeviceId, request.Fast), HttpContext.Connection.RemoteIpAddress?.ToString(), cancellationToken);
        return Ok(new BidResponse(result.BidId, result.Accepted, result.Reason, result.HighAmount, result.CloseAt));
    }
}
