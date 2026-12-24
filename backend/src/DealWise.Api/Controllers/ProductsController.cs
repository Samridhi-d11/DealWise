using DealWise.Application.Insights;
using DealWise.Application.Prices;
using DealWise.Infrastructure.Insights;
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

    // Runs only when the shopper asks, because it reads store pages through paid providers.
    [HttpGet("insights"), EnableRateLimiting("insights")]
    public async Task<ActionResult<ProductInsights>> Insights(Guid variant, [FromServices] CachedInsights insights,
        CancellationToken token)
    {
        if (insights.IsAvailable) return await insights.ExecuteAsync(variant, token);
        return Problem(statusCode: 503, title: "Reading reviews and offers isn’t set up yet.",
            extensions: new Dictionary<string, object?> { ["code"] = "insights_disabled" });
    }
}
