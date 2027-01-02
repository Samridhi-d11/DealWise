using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;

namespace DealWise.IntegrationTests;

// Registered only by ErrorContractTests in the in-memory test host.
[ApiController]
[Route("test-errors")]
public sealed class TestErrorsController : ControllerBase
{
    [HttpGet("oversized")]
    public IActionResult Oversized() =>
        throw new Microsoft.AspNetCore.Http.BadHttpRequestException("private diagnostic", 413);

    [HttpGet("failure")]
    public IActionResult Failure() => throw new InvalidOperationException("private diagnostic");

    [HttpGet("timeout")]
    public IActionResult TimeoutFailure() => throw new TimeoutException("private diagnostic");

    [HttpGet("upstream")]
    public IActionResult UpstreamFailure() => throw new HttpRequestException("private diagnostic");

    [HttpGet("invalid")]
    public IActionResult Invalid() =>
        throw new ValidationException(new[] { new ValidationFailure("Name", "Required") });
}
