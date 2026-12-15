using LeakeyBid.AdminApi.Contracts;
using LeakeyBid.Application.Listings;
using Microsoft.AspNetCore.Mvc;

namespace LeakeyBid.AdminApi.Controllers;

[ApiController]
[Route("api/v1/admin")]
public sealed class ListingsController(ListingService service) : ControllerBase
{
    [HttpPost("consignors")]
    public async Task<ActionResult<object>> CreateConsignor(CreateConsignorRequest request, CancellationToken cancellationToken)
    {
        var id = await service.CreateConsignorAsync(new ConsignorDraft(request.Name, request.Type, request.ContactName, request.Phone, request.StatementEmail), request.ActorId, cancellationToken);
        return Ok(new { id });
    }

    [HttpPost("listings")]
    public async Task<ActionResult<object>> CreateListing(CreateListingRequest request, CancellationToken cancellationToken)
    {
        var id = await service.CreateDraftAsync(new ListingDraft(request.VehicleId, request.ConsignorId, request.YardId, request.ConsignorReference, request.SaleReason, request.Runs, request.PriceGuideMin, request.PriceGuideMax, request.ActorId), cancellationToken);
        return Ok(new { id, status = "draft" });
    }
}
