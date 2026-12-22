using System.Globalization;
using System.Security.Claims;
using DealWise.Application.Memberships;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DealWise.Api.Controllers;

[ApiController, Authorize, Route("api/v1/memberships")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class MembershipsController : ControllerBase
{
    private long Owner => long.Parse(User.FindFirstValue("sub")!, CultureInfo.InvariantCulture);

    [HttpGet, EnableRateLimiting("memberships-read")]
    public Task<MembershipOption[]> List([FromServices] IMembershipStore store, CancellationToken token) =>
        store.ListAsync(Owner, token);

    [HttpPost, EnableRateLimiting("memberships-write")]
    public async Task<IActionResult> Add(AddMembership input, [FromServices] IMembershipStore store,
        CancellationToken token) => Result(await store.SaveAsync(Owner, input, false, token));

    [HttpPut("{merchant}/{plan}"), EnableRateLimiting("memberships-write")]
    public async Task<IActionResult> Update(string merchant, string plan, UpdateMembership input,
        [FromServices] IMembershipStore store, CancellationToken token) =>
        Result(await store.SaveAsync(Owner, new AddMembership(merchant, plan, input.ExpiresOn), true, token));

    [HttpDelete("{merchant}/{plan}"), EnableRateLimiting("memberships-write")]
    public async Task<IActionResult> Remove(string merchant, string plan, [FromServices] IMembershipStore store,
        CancellationToken token) =>
        await store.RemoveAsync(Owner, merchant, plan, token) ? NoContent() : NotFound();

    private IActionResult Result(MembershipResult result) => result switch
    {
        MembershipResult.Saved => NoContent(),
        MembershipResult.Missing => NotFound(),
        MembershipResult.Duplicate => Problem(statusCode: 409, title: "Membership already saved."),
        _ => Problem(statusCode: 400, title: "Check the plan and expiry date.")
    };
}
