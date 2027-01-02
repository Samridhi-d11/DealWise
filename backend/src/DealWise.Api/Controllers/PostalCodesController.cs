using DealWise.Application.PostalCodes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DealWise.Api.Controllers;

[ApiController, Route("api/v1/postal-codes"), EnableRateLimiting("postal")]
public sealed class PostalCodesController(LookupPostalCode lookup) : ControllerBase
{
    [HttpGet("{postalCode}")]
    public async Task<ActionResult<PostalCodeResult>> Get(string postalCode, CancellationToken token)
    {
        var result = await lookup.ExecuteAsync(postalCode, token);
        return result is null
            ? Problem(statusCode: 503, title: "Enter your location manually or retry.")
            : Ok(result);
    }
}
