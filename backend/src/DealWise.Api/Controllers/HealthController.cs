using Microsoft.AspNetCore.Mvc;

namespace DealWise.Api.Controllers;

[ApiController]
[Route("api/v1/health")]
public sealed class HealthController : ControllerBase
{
    /// <summary>Checks API liveness without contacting MySQL or external services.</summary>
    [HttpGet]
    public ActionResult<HealthResponse> Get() => Ok(new HealthResponse("ok"));
}
