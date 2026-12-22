using System.Globalization;
using System.Security.Claims;
using DealWise.Application.Benefits;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DealWise.Api.Controllers;

[ApiController, Authorize, Route("api/v1/benefits")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class BenefitsController : ControllerBase
{
    private long Owner => long.Parse(User.FindFirstValue("sub")!, CultureInfo.InvariantCulture);

    [HttpGet, EnableRateLimiting("benefits-read")]
    public async Task<ActionResult<CardEstimate[]>> Estimate([FromQuery] BenefitQuery query,
        [FromServices] EstimateBenefits benefits, CancellationToken token)
    {
        var cards = await benefits.ExecuteAsync(Owner, query, token);
        return cards is null ? Problem(statusCode: 400, title: "Choose a supported store.") : cards;
    }
}
