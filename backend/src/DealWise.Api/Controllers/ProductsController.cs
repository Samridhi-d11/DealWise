using DealWise.Application.Prices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DealWise.Api.Controllers;

[ApiController, Authorize, Route("api/v1/products/{variant:guid}")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ProductsController : ControllerBase
{
    [HttpGet("history"), EnableRateLimiting("products-read")]
    public Task<HistoryView> History(Guid variant, [FromServices] ReadPriceHistory history, CancellationToken token) =>
        history.ExecuteAsync(variant, token);
}
