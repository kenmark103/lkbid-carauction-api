using LeakeyBid.AdminApi.Contracts;
using LeakeyBid.Application.Sales;
using Microsoft.AspNetCore.Mvc;

namespace LeakeyBid.AdminApi.Controllers;

[ApiController]
[Route("api/v1/admin/gate")]
public sealed class GateController(SalesService service) : ControllerBase
{
    [HttpPost("passes")]
    public async Task<ActionResult<object>> Issue(IssueGatePassRequest request, CancellationToken cancellationToken) => Ok(new { id = await service.IssueGatePassAsync(new GatePassCommand(request.SaleId, request.Code, request.TokenHash, request.Collector, request.IdLast4, request.IdHash, request.YardId, request.Days), request.ActorId, cancellationToken) });

    [HttpPost("scans")]
    public async Task<ActionResult<object>> Scan(UseGatePassRequest request, CancellationToken cancellationToken) => Ok(new { result = await service.UseGatePassAsync(new GateScanCommand(request.TokenHash, request.YardId, request.Device, request.CollectorIdHash, request.PlateSeen), request.ActorId, cancellationToken) });
}
