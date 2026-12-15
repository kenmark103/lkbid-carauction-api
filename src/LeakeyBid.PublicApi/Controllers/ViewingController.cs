using LeakeyBid.Application.Auctions;
using LeakeyBid.PublicApi.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace LeakeyBid.PublicApi.Controllers;

[ApiController]
[Route("api/v1/viewings")]
public sealed class ViewingController(ViewingService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ViewingBookingResponse>> Book(BookViewingRequest request, CancellationToken cancellationToken)
    {
        var result = await service.BookAsync(new ViewingBookingCommand(request.BidderId, request.YardId, request.Kind, request.StartsAt, request.ListingIds, request.Channel), cancellationToken);
        return Ok(new ViewingBookingResponse(result.BookingId, result.Booked, result.Reason));
    }
}
