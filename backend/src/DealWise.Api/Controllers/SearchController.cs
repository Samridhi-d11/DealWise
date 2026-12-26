using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Security.Claims;
using DealWise.Application.Saved;
using DealWise.Application.Search;
using DealWise.Domain.Saved;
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
        [FromServices] CachedSearch search, [FromServices] IHistoryStore history, CancellationToken token,
        [FromQuery(Name = "saved")] bool isSaved = false)
    {
        if (!search.IsAvailable) return Unavailable("search_disabled", "Product search isn’t set up yet.");
        try
        {
            var result = await search.ExecuteAsync(text, isSaved, token);
            if (result is null)
                return Problem(statusCode: 400, title: "Enter a product name or a product link from a supported store.");
            await RememberAsync(text, result, history, token);
            return result;
        }
        catch (SourceUnavailableException error)
        {
            logger.LogWarning("Product search failed: {Reason}", error.Message);
            return Unavailable("search_unavailable", "Stores couldn’t be checked right now.");
        }
    }

    // Only searches that matched a product are kept, so mistyped or private text is not stored.
    private async Task RememberAsync(string text, SearchResult result, IHistoryStore history, CancellationToken token)
    {
        if (result.Offers.Length + result.Choices.Length == 0) return;
        if (SearchPhrase.ForHistory(text, result.Product, result.Variant) is not { } phrase) return;
        try
        {
            await history.RecordAsync(long.Parse(User.FindFirstValue("sub")!, CultureInfo.InvariantCulture), phrase, token);
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            logger.LogWarning("Search history was not saved: {Reason}", error.GetType().Name);
        }
    }

    private ObjectResult Unavailable(string code, string title) =>
        Problem(statusCode: 503, title: title, extensions: new Dictionary<string, object?> { ["code"] = code });
}
