using Microsoft.AspNetCore.Mvc;

namespace DealWise.Api.Errors;

internal static class ProblemResults
{
    // The code lets the frontend tell problems with the same status apart.
    internal static ObjectResult ProblemWithCode(
        this ControllerBase controller, int status, string code, string title) =>
        controller.Problem(statusCode: status, title: title,
            extensions: new Dictionary<string, object?> { ["code"] = code });
}
