using System.Globalization;
using System.Security.Claims;
using DealWise.Application.Savings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DealWise.Api.Controllers;

[ApiController, Authorize, Route("api/v1/savings")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class SavingsController : ControllerBase
{
    private long Owner => long.Parse(User.FindFirstValue("sub")!, CultureInfo.InvariantCulture);

    // An empty list means no store has a complete price from the last 24 hours.
    [HttpGet("{variant:guid}"), EnableRateLimiting("savings-read")]
    public Task<StoreSaving[]> Compare(Guid variant, [FromServices] CompareSavings savings, CancellationToken token) =>
        savings.ExecuteAsync(Owner, variant, token);
}
