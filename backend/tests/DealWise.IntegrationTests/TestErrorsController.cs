using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;

namespace DealWise.IntegrationTests;

// Registered only by ErrorContractTests in the in-memory test host.
[ApiController]
[Route("test-errors")]
public sealed class TestErrorsController : ControllerBase
{
    [HttpGet("failure")]
    public IActionResult Failure() => throw new InvalidOperationException("private diagnostic");

    [HttpGet("invalid")]
    public IActionResult Invalid() =>
        throw new ValidationException(new[] { new ValidationFailure("Name", "Required") });
}
