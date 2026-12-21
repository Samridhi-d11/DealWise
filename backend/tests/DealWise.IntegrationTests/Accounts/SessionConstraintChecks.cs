using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace DealWise.IntegrationTests.Accounts;

internal static class SessionConstraintChecks
{
    public static async Task VerifyAsync(DealWiseDbContext db, long userId)
    {
        var now = DateTime.UtcNow;
        var hash = new byte[32];
        await InsertAsync(db, userId, hash, now, now.AddDays(7));
        var duplicate = await Assert.ThrowsAsync<MySqlException>(
            () => InsertAsync(db, userId, hash, now, now.AddDays(7)));
        Assert.Equal(1062, duplicate.Number);

        var expired = await Assert.ThrowsAsync<MySqlException>(
            () => InsertAsync(db, userId, Enumerable.Repeat((byte)1, 32).ToArray(), now, now));
        Assert.Equal(3819, expired.Number);
        var truncated = await Assert.ThrowsAsync<MySqlException>(
            () => InsertAsync(db, userId, new byte[31], now, now.AddDays(7)));
        Assert.Equal(3819, truncated.Number);
    }

    private static Task<int> InsertAsync(DealWiseDbContext db, long userId, byte[] digest,
        DateTime created, DateTime expires) =>
        db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO refresh_tokens (user_id, token_hash, session_id, token_family_id, created_at, expires_at)
            VALUES ({userId}, {digest}, {Guid.NewGuid().ToByteArray(true)}, {Guid.NewGuid().ToByteArray(true)},
                    {created}, {expires})
            """);
}
