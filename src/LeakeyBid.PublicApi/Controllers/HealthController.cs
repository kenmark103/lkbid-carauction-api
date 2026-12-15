using Microsoft.AspNetCore.Mvc;
using LeakeyBid.PublicApi.Contracts;

namespace LeakeyBid.PublicApi.Controllers;

[ApiController]
[Route("health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public ActionResult<HealthResponse> Get() => Ok(new HealthResponse("healthy"));
}
