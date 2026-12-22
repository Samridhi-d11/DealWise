using System.ComponentModel.DataAnnotations;
using DealWise.Application.Search;
using DealWise.Infrastructure.Search;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DealWise.Api.Controllers;

[ApiController, Authorize, Route("api/v1/search")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class SearchController(ILogger<SearchController> logger) : ControllerBase
{
    [HttpGet, EnableRateLimiting("search")]
    public async Task<ActionResult<SearchResult>> Find([FromQuery(Name = "q"), Required, StringLength(500, MinimumLength = 3)] string text,
        [FromServices] CachedSearch search, CancellationToken token)
    {
        if (!search.IsAvailable) return Unavailable("search_disabled", "Product search isn’t set up yet.");
        try
        {
            var result = await search.ExecuteAsync(text, token);
            return result is null
                ? Problem(statusCode: 400, title: "Enter a product name or a product link from a supported store.")
                : result;
        }
        catch (SourceUnavailableException error)
        {
            logger.LogWarning("Product search failed: {Reason}", error.Message);
            return Unavailable("search_unavailable", "Stores couldn’t be checked right now.");
        }
    }

    private ObjectResult Unavailable(string code, string title) =>
        Problem(statusCode: 503, title: title, extensions: new Dictionary<string, object?> { ["code"] = code });
}
