using System.Globalization;
using System.Security.Claims;
using DealWise.Application.Saved;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DealWise.Api.Controllers;

[ApiController, Authorize, Route("api/v1/history")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class HistoryController(IHistoryStore store) : ControllerBase
{
    private long Owner => long.Parse(User.FindFirstValue("sub")!, CultureInfo.InvariantCulture);

    [HttpGet, EnableRateLimiting("saved-read")]
    public Task<HistoryEntry[]> List(CancellationToken token) => store.ListAsync(Owner, token);

    [HttpDelete("{id:guid}"), EnableRateLimiting("saved-write")]
    public async Task<IActionResult> Remove(Guid id, CancellationToken token) =>
        await store.RemoveAsync(Owner, id, token) ? NoContent() : NotFound();

    [HttpDelete, EnableRateLimiting("saved-write")]
    public async Task<IActionResult> Clear(CancellationToken token)
    {
        await store.ClearAsync(Owner, token);
        return NoContent();
    }
}
