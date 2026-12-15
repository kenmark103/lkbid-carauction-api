using LeakeyBid.Application.Operations;
using Microsoft.AspNetCore.Mvc;

namespace LeakeyBid.Worker.Callbacks;

[ApiController]
[Route("internal/audit")]
public sealed class AuditController(AuditService service) : ControllerBase
{
    [HttpPost("seal")]
    public async Task<ActionResult<object>> Seal(CancellationToken cancellationToken) => Ok(new { id = await service.SealBatchAsync(Guid.Empty, cancellationToken) });

    [HttpGet("verify")]
    public async Task<IActionResult> Verify(CancellationToken cancellationToken) => Ok(await service.VerifyAsync(cancellationToken));

    [HttpPost("anonymise/{bidderId:guid}")]
    public async Task<IActionResult> Anonymise(Guid bidderId, CancellationToken cancellationToken)
    {
        await service.AnonymiseBidderAsync(bidderId, Guid.Empty, cancellationToken);
        return NoContent();
    }
}
