using System.Globalization;
using System.Security.Claims;

namespace DealWise.Api.Authentication;

// The access token names the user and the session. The owner always comes from here, never from the request.
internal static class UserClaims
{
    internal const string UserId = "sub";
    internal const string SessionId = "sid";

    // Only for signed-in requests, where the token was already validated.
    internal static long GetUserId(this ClaimsPrincipal user) =>
        long.Parse(user.FindFirstValue(UserId)!, CultureInfo.InvariantCulture);
}
