using DealWise.Api.Authentication;
using DealWise.Application.Accounts;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DealWise.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class SessionController(
    IValidator<LoginRequest> validator, IAccountSessions? sessions = null) : ControllerBase
{
    private const string CookieName = "dw.refresh";
    // One letter for the kind of session, then 32 random bytes in hex.
    private const int SecretLength = 65;

    [HttpPost("login"), EnableRateLimiting("sign-in")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken token)
    {
        if (!TrustedRequest()) return StatusCode(403);
        if (sessions is null) return StatusCode(503);
        await validator.ValidateAndThrowAsync(request, token);
        var session = await sessions.LoginAsync(request, HttpContext.TraceIdentifier, token);
        return session is null ? Unauthorized() : SignedIn(session);
    }

    [HttpPost("refresh"), EnableRateLimiting("session")]
    public async Task<IActionResult> Refresh(CancellationToken token)
    {
        if (!TrustedRequest()) return StatusCode(403);
        if (sessions is null) return StatusCode(503);
        if (Request.Cookies[CookieName] is not { Length: SecretLength } secret) return Unauthorized();
        var session = await sessions.RefreshAsync(secret, token);
        if (session is not null) return SignedIn(session);
        Response.Cookies.Delete(CookieName, CookieSettings());
        return Unauthorized();
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken token)
    {
        if (!TrustedRequest()) return StatusCode(403);
        if (sessions is null) return StatusCode(503);
        if (Request.Cookies[CookieName] is { Length: SecretLength } secret)
            await sessions.LogoutAsync(secret, HttpContext.TraceIdentifier, token);
        Response.Cookies.Delete(CookieName, CookieSettings());
        return NoContent();
    }

    [Authorize]
    [HttpPost("change-password"), EnableRateLimiting("sign-in")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request,
        [FromServices] IValidator<ChangePasswordRequest> passwordValidator, CancellationToken token)
    {
        if (!TrustedRequest()) return StatusCode(403);
        var store = HttpContext.RequestServices.GetService<IProfileStore>();
        if (store is null) return StatusCode(503);
        await passwordValidator.ValidateAndThrowAsync(request, token);
        var id = User.GetUserId();
        var result = await store.ChangePasswordAsync(id, request, HttpContext.TraceIdentifier, token);
        if (result == PasswordChangeResult.InvalidPassword)
            return Problem(statusCode: 422, title: "Current password is incorrect.");
        if (result != PasswordChangeResult.Changed)
            return Problem(statusCode: 409, title: "Could not change password. Please try again.");
        Response.Cookies.Delete(CookieName, CookieSettings());
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public ActionResult<AccountProfile> Me() => Ok(HttpContext.Items[typeof(AccountProfile)]);

    // Custom header requires a preflight outside this origin. No cross-origin requests are allowed.
    private bool TrustedRequest() => Request.Headers["X-DealWise"] == "1" &&
        (!Request.Headers.TryGetValue("Sec-Fetch-Site", out var site) || site == "same-origin");

    private CookieOptions CookieSettings() => new()
    {
        HttpOnly = true, SameSite = SameSiteMode.Strict, Path = "/api/v1/auth",
        Secure = Request.IsHttps || !Request.Host.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
            && Request.Host.Host != "127.0.0.1"
    };

    private IActionResult SignedIn(UserSession session)
    {
        var settings = CookieSettings();
        if (session.Persistent) settings.Expires = new DateTimeOffset(session.ExpiresAt, TimeSpan.Zero);
        Response.Cookies.Append(CookieName, session.RefreshToken, settings);
        var tokens = HttpContext.RequestServices.GetRequiredService<AccessTokens>();
        return Ok(new { accessToken = tokens.Create(session) });
    }
}
