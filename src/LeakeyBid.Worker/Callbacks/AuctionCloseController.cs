using LeakeyBid.Application.Sales;
using Microsoft.AspNetCore.Mvc;

namespace LeakeyBid.Worker.Callbacks;

[ApiController]
[Route("internal/auctions")]
public sealed class AuctionCloseController(SalesService service) : ControllerBase
{
    [HttpPost("{auctionId:guid}/lots/{lotId:guid}/close")]
    public async Task<ActionResult<object>> CloseLot(Guid auctionId, Guid lotId, CancellationToken cancellationToken) => Ok(new { saleId = await service.CloseLotAsync(lotId, Guid.Empty, cancellationToken) });

    [HttpPost("{auctionId:guid}/finish")]
    public async Task<ActionResult<object>> Finish(Guid auctionId, CancellationToken cancellationToken) => Ok(new { status = await service.FinishAuctionAsync(auctionId, Guid.Empty, cancellationToken) });
}
