using System.Security.Cryptography;
using System.Text;
using DealWise.Application.Accounts;

namespace DealWise.Infrastructure.Identity;

internal static class SessionSecrets
{
    private const char Persistent = 'P', Temporary = 'S';
    private const int RandomBytes = 32, PersistentDays = 30, TemporaryDays = 7;

    internal static byte[] Hash(string secret) => SHA256.HashData(Encoding.UTF8.GetBytes(secret));

    internal static bool IsPersistent(string secret) => secret.StartsWith(Persistent);

    internal static UserSession Issue(long userId, bool persistent, DateTime now, RefreshToken? previous = null)
    {
        // The persistence marker is included in the digest and cannot be changed independently.
        var secret = (persistent ? Persistent : Temporary)
            + Convert.ToHexString(RandomNumberGenerator.GetBytes(RandomBytes));
        return new UserSession
        {
            UserId = userId, SessionId = previous?.SessionId ?? Guid.NewGuid(),
            RefreshToken = secret, Persistent = persistent,
            ExpiresAt = previous?.ExpiresAt ?? now.AddDays(persistent ? PersistentDays : TemporaryDays)
        };
    }

    internal static RefreshToken Row(UserSession session, DateTime now, Guid? family = null) => new()
    {
        UserId = session.UserId, TokenHash = Hash(session.RefreshToken),
        SessionId = session.SessionId, TokenFamilyId = family ?? Guid.NewGuid(),
        CreatedAt = now, ExpiresAt = session.ExpiresAt
    };
}
