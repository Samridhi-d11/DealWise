using DealWise.Api.Authentication;
using DealWise.Application.Accounts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DealWise.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(RegisterUser register) : ControllerBase
{
    [HttpPost("register"), EnableRateLimiting("sign-in")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Register(RegistrationRequest request, CancellationToken token)
    {
        if (!Request.IsTrusted()) return StatusCode(403);
        var result = await register.ExecuteAsync(request, token);
        return result switch
        {
            RegistrationResult.Created => StatusCode(StatusCodes.Status201Created),
            RegistrationResult.DuplicateEmail => Problem(statusCode: 409, title: "Email already registered."),
            _ => Problem(statusCode: 503, title: "Registration is temporarily unavailable.")
        };
    }
}
