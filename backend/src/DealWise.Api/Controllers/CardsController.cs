using System.Globalization;
using System.Security.Claims;
using DealWise.Application.Cards;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DealWise.Api.Controllers;

[ApiController, Authorize, Route("api/v1/cards")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class CardsController : ControllerBase
{
    private long Owner => long.Parse(User.FindFirstValue("sub")!, CultureInfo.InvariantCulture);

    [HttpGet, EnableRateLimiting("cards-read")]
    public async Task<CardCatalog> Get([FromServices] ICardStore store, CancellationToken token) =>
        await store.ReadAsync(Owner, token);

    [HttpPost, EnableRateLimiting("cards-write")]
    public async Task<IActionResult> Add(CardInput input, [FromServices] ICardStore store, CancellationToken token) =>
        Result(await store.SaveAsync(Owner, null, input, token));

    [HttpPut("{id:guid}"), EnableRateLimiting("cards-write")]
    public async Task<IActionResult> Edit(Guid id, CardInput input, [FromServices] ICardStore store,
        CancellationToken token) => Result(await store.SaveAsync(Owner, id, input, token));

    [HttpDelete("{id:guid}"), EnableRateLimiting("cards-write")]
    public async Task<IActionResult> Remove(Guid id, [FromServices] ICardStore store, CancellationToken token) =>
        await store.RemoveAsync(Owner, id, token) ? NoContent() : NotFound();

    private IActionResult Result(CardResult result) => result switch
    {
        CardResult.Saved => NoContent(),
        CardResult.Missing => NotFound(),
        CardResult.Duplicate => Problem(statusCode: 409, title: "You already saved this card."),
        _ => Problem(statusCode: 400, title: "Choose a supported card and network.")
    };
}
