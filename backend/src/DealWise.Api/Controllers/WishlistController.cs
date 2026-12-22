using System.Globalization;
using System.Security.Claims;
using DealWise.Application.Saved;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DealWise.Api.Controllers;

[ApiController, Authorize, Route("api/v1/wishlist")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class WishlistController(IWishlistStore store) : ControllerBase
{
    private long Owner => long.Parse(User.FindFirstValue("sub")!, CultureInfo.InvariantCulture);

    [HttpGet, EnableRateLimiting("saved-read")]
    public Task<WishlistEntry[]> List([FromServices] ReadWishlist wishlist, CancellationToken token) =>
        wishlist.ExecuteAsync(Owner, token);

    [HttpPut("{variant:guid}"), EnableRateLimiting("saved-write")]
    public async Task<IActionResult> Save(Guid variant, CancellationToken token) =>
        await store.SaveAsync(Owner, variant, token) switch
        {
            WishlistResult.Saved => NoContent(),
            WishlistResult.UnknownProduct => NotFound(),
            _ => Problem(statusCode: 409, title: "Your wishlist holds up to 100 products.")
        };

    [HttpDelete("{variant:guid}"), EnableRateLimiting("saved-write")]
    public async Task<IActionResult> Remove(Guid variant, CancellationToken token) =>
        await store.RemoveAsync(Owner, variant, token) ? NoContent() : NotFound();
}
