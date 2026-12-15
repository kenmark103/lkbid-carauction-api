using LeakeyBid.AdminApi.Contracts;
using LeakeyBid.Application.Approvals;
using Microsoft.AspNetCore.Mvc;

namespace LeakeyBid.AdminApi.Controllers;

[ApiController]
[Route("api/v1/admin/approvals")]
public sealed class ApprovalController(ApprovalService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<object>> Create(CreateApprovalRequest request, CancellationToken cancellationToken)
    {
        var id = await service.CreateAsync(new CreateApprovalCommand(request.Type, request.SubjectType, request.SubjectId, request.Before, request.After, request.Reason, request.RequestedBy), cancellationToken);
        return Ok(new { id });
    }

    [HttpPost("{id:guid}/decide")]
    public async Task<IActionResult> Decide(Guid id, DecideApprovalRequest request, CancellationToken cancellationToken)
    {
        await service.DecideAsync(new DecideApprovalCommand(id, request.ApproverId, request.Decision, request.Note), request.RequesterId, cancellationToken);
        return NoContent();
    }
}
