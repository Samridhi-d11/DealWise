namespace DealWise.Api.Authentication;

internal static class RequestTrust
{
    // Custom header requires a preflight outside this origin. No cross-origin requests are allowed.
    internal static bool IsTrusted(this HttpRequest request) => request.Headers["X-DealWise"] == "1" &&
        (!request.Headers.TryGetValue("Sec-Fetch-Site", out var site) || site == "same-origin");
}
