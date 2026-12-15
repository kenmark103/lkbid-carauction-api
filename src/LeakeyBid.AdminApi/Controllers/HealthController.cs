using Microsoft.AspNetCore.Mvc;
using LeakeyBid.AdminApi.Contracts;

namespace LeakeyBid.AdminApi.Controllers;

[ApiController]
[Route("health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public ActionResult<HealthResponse> Get() => Ok(new HealthResponse("healthy"));
}
