using System.Globalization;
using System.Security.Claims;
using DealWise.Application.Accounts;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DealWise.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/profile")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ProfileController(IValidator<UpdateProfileRequest> validator, IProfileStore? store = null)
    : ControllerBase
{
    [HttpPatch, EnableRateLimiting("profile-write")]
    public async Task<ActionResult<AccountProfile>> Update(UpdateProfileRequest request, CancellationToken token)
    {
        if (store is null) return StatusCode(503);
        await validator.ValidateAndThrowAsync(request, token);
        var id = long.Parse(User.FindFirstValue("sub")!, CultureInfo.InvariantCulture);
        var updated = await store.UpdateAsync(id, request, token);
        return updated is null ? Problem(statusCode: 409, title: "Reload your profile and retry.") : Ok(updated);
    }
}
