using DealWise.Application.Savings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DealWise.Api.Controllers;

[ApiController, Authorize, Route("api/v1/gift-cards")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class GiftCardsController : ControllerBase
{
    [HttpGet, EnableRateLimiting("benefits-read")]
    public Task<GiftCardOption[]> List([FromServices] IGiftCardQueries cards, CancellationToken token) =>
        cards.ListAsync(token);
}
