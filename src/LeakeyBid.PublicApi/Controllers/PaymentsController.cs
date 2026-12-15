using LeakeyBid.Application.Abstractions;
using LeakeyBid.Application.Payments;
using LeakeyBid.PublicApi.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace LeakeyBid.PublicApi.Controllers;

[ApiController]
[Route("api/v1/deposits")]
public sealed class PaymentsController(PaymentService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<DepositResponse>> Create(CreateDepositRequest request, CancellationToken cancellationToken)
    {
        var key = Request.GetRequiredIdempotencyKey();
        var deposit = await service.CreateDepositAsync(new CreateDepositCommand(request.BidderId, request.AuctionId, request.TierId, request.Amount, request.LotsCovered, request.Method, key), cancellationToken);
        return Ok(new DepositResponse(deposit.DepositId, deposit.PaymentIntentId, deposit.Amount, deposit.Status));
    }
}
