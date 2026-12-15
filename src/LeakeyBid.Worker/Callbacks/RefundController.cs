using LeakeyBid.Application.Refunds;
using Microsoft.AspNetCore.Mvc;

namespace LeakeyBid.Worker.Callbacks;

public sealed record CreateRefundRequest(Guid DepositId, string IdempotencyKey);
public sealed record RecordPayoutResultRequest(string Result, string? Code, bool Confirmed);

[ApiController]
[Route("internal/refunds")]
public sealed class RefundController(RefundService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<object>> Create(CreateRefundRequest request, CancellationToken cancellationToken) => Ok(new { id = await service.CreateAsync(request.DepositId, request.IdempotencyKey, Guid.Empty, cancellationToken) });

    [HttpPost("{refundId:guid}/start")]
    public async Task<ActionResult<object>> Start(Guid refundId, CancellationToken cancellationToken) => Ok(new { attemptId = await service.StartPayoutAsync(refundId, Guid.Empty, cancellationToken) });

    [HttpPost("attempts/{attemptId:guid}/result")]
    public async Task<IActionResult> Result(Guid attemptId, RecordPayoutResultRequest request, CancellationToken cancellationToken)
    {
        await service.RecordResultAsync(new PayoutResultCommand(attemptId, request.Result, request.Code, request.Confirmed), Guid.Empty, cancellationToken);
        return NoContent();
    }
}
