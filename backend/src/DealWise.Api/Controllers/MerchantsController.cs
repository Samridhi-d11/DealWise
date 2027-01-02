using DealWise.Application.Merchants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DealWise.Api.Controllers;

[ApiController, Authorize, Route("api/v1/merchants")]
public sealed class MerchantsController : ControllerBase
{
    [HttpGet, EnableRateLimiting("benefits-read")]
    public Task<MerchantOption[]> List([FromServices] IMerchantQueries merchants, CancellationToken token) =>
        merchants.ListAsync(token);
}
