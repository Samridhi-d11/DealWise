using DealWise.Application.Alternatives;
using DealWise.Application.Prices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DealWise.Api.Controllers;

[ApiController, Authorize, Route("api/v1/products/{variant:guid}")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ProductsController : ControllerBase
{
    // An empty list means nothing comparable was seen in the last 24 hours.
    [HttpGet("alternatives"), EnableRateLimiting("products-read")]
    public Task<Alternative[]> Alternatives(Guid variant, [FromServices] FindAlternatives finder, CancellationToken token) =>
        finder.ExecuteAsync(variant, token);

    [HttpGet("history"), EnableRateLimiting("products-read")]
    public Task<HistoryView> History(Guid variant, [FromServices] ReadPriceHistory history, CancellationToken token) =>
        history.ExecuteAsync(variant, token);
}
