using System.ComponentModel.DataAnnotations;
using DealWise.Api.Authentication;
using DealWise.Api.Errors;
using DealWise.Application.Saved;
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
    public async Task<ActionResult<SearchResult>> Find(
        [FromQuery(Name = "q"), Required, StringLength(500, MinimumLength = 3)] string text,
        [FromServices] CachedSearch search, [FromServices] RememberSearch remember, CancellationToken token,
        [FromQuery(Name = "saved")] bool isSaved = false)
    {
        if (!search.IsAvailable)
            return this.ProblemWithCode(503, "search_disabled", "Product search isn’t set up yet.");
        try
        {
            var result = await search.ExecuteAsync(text, isSaved, token);
            if (result is null)
                return Problem(statusCode: 400,
                    title: "Enter a product name or a product link from a supported store.");
            await RememberAsync(remember, text, result, token);
            return result;
        }
        catch (SourceUnavailableException error)
        {
            logger.LogWarning("Product search failed: {Reason}", error.Message);
            return this.ProblemWithCode(503, "search_unavailable", "Stores couldn’t be checked right now.");
        }
    }

    // The shopper still gets the prices when history cannot be saved.
    private async Task RememberAsync(
        RememberSearch remember, string text, SearchResult result, CancellationToken token)
    {
        try
        {
            await remember.ExecuteAsync(User.GetUserId(), text, result, token);
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            logger.LogWarning("Search history was not saved: {Reason}", error.GetType().Name);
        }
    }
}
