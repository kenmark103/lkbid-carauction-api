using LeakeyBid.Application.Sales;
using LeakeyBid.PublicApi.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace LeakeyBid.PublicApi.Controllers;

[ApiController]
[Route("api/v1/sales")]
public sealed class SalesController(SalesService service) : ControllerBase
{
    [HttpGet("{saleId:guid}/outstanding")]
    public async Task<ActionResult<OutstandingResponse>> Outstanding(Guid saleId, CancellationToken cancellationToken) => Ok(new OutstandingResponse(await service.OutstandingAsync(saleId, cancellationToken)));
}
