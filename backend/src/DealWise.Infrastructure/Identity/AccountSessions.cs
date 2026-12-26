using DealWise.Application.Accounts;
using DealWise.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DealWise.Infrastructure.Identity;

internal sealed class AccountSessions(
    DealWiseDbContext db, UserManager<ApplicationUser> users, TimeProvider clock) : IAccountSessions
{
    private DbSet<RefreshToken> Tokens => db.Set<RefreshToken>();

    public async Task<UserSession?> LoginAsync(LoginRequest request, string traceId, CancellationToken token)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(token);
        var email = users.NormalizeEmail(request.Email.Trim());
        var rows = await db.Users.FromSqlInterpolated(
            $"SELECT * FROM users WHERE normalized_email = {email} FOR UPDATE").ToListAsync(token);
        var user = rows.SingleOrDefault();
        var accepted = user is { IsActive: true } && !await users.IsLockedOutAsync(user)
            && await CheckPasswordAsync(user, request.Password);
        var now = clock.GetUtcNow().UtcDateTime;
        Audit(user?.Id, AuthenticationEvent.Login, accepted, traceId, now);
        UserSession? session = null;
        if (accepted && user is not null)
        {
            user.LastLoginAt = now;
            session = SessionSecrets.Issue(user.Id, request.RememberMe, now);
            Tokens.Add(SessionSecrets.Row(session, now));
        }
        await db.SaveChangesAsync(token);
        await transaction.CommitAsync(token);
        return session;
    }

    private async Task<bool> CheckPasswordAsync(ApplicationUser user, string password)
    {
        if (!await users.CheckPasswordAsync(user, password))
        {
            await users.AccessFailedAsync(user);
            return false;
        }
        return (await users.ResetAccessFailedCountAsync(user)).Succeeded;
    }

    public async Task<UserSession?> RefreshAsync(string secret, CancellationToken token)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(token);
        var old = await LockAsync(secret, token);
        var now = clock.GetUtcNow().UtcDateTime;
        if (old is null || old.ExpiresAt <= now) return null;
        if (old.RevokedAt is not null)
        {
            if (old.ReplacedByTokenId.HasValue)
                await RevokeFamilyAsync(old.TokenFamilyId, now, "Reuse", token);
            await transaction.CommitAsync(token);
            return null;
        }
        if (!await db.Users.AnyAsync(u => u.Id == old.UserId && u.IsActive, token)) return null;

        var session = SessionSecrets.Issue(old.UserId, SessionSecrets.IsPersistent(secret), now, old);
        var next = SessionSecrets.Row(session, now, old.TokenFamilyId);
        Tokens.Add(next);
        await db.SaveChangesAsync(token);
        old.Revoke(now, "Rotated", next.Id);
        await db.SaveChangesAsync(token);
        await transaction.CommitAsync(token);
        return session;
    }

    public async Task LogoutAsync(string secret, string traceId, CancellationToken token)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(token);
        var row = await LockAsync(secret, token);
        if (row is null) return;
        var now = clock.GetUtcNow().UtcDateTime;
        await RevokeFamilyAsync(row.TokenFamilyId, now, "Logout", token);
        Audit(row.UserId, AuthenticationEvent.Logout, true, traceId, now);
        await db.SaveChangesAsync(token);
        await transaction.CommitAsync(token);
    }

    private async Task<RefreshToken?> LockAsync(string secret, CancellationToken token)
    {
        var digest = SessionSecrets.Hash(secret);
        var rows = await Tokens.FromSqlInterpolated(
            $"SELECT * FROM refresh_tokens WHERE token_hash = {digest} FOR UPDATE").ToListAsync(token);
        return rows.SingleOrDefault();
    }

    private async Task RevokeFamilyAsync(Guid family, DateTime now, string reason, CancellationToken token)
    {
        var active = await Tokens.Where(t => t.TokenFamilyId == family && t.RevokedAt == null)
            .ToListAsync(token);
        foreach (var row in active) row.Revoke(now, reason);
        await db.SaveChangesAsync(token);
    }

    public Task<AccountProfile?> ProfileAsync(long userId, Guid sessionId, CancellationToken token)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        return db.Users.Where(u => u.Id == userId && u.IsActive &&
                Tokens.Any(t => t.UserId == u.Id && t.SessionId == sessionId &&
                    t.RevokedAt == null && t.ExpiresAt > now))
            .Select(u => new AccountProfile(u.FullName, u.Email!, u.PhoneNumber!)).SingleOrDefaultAsync(token);
    }

    private void Audit(long? userId, short kind, bool success, string traceId, DateTime now) =>
        db.Add(new AuthenticationEvent
        {
            UserId = userId, EventType = kind, OccurredAt = now, CorrelationId = traceId,
            IsSuccessful = success, FailureReasonCode = success ? null : "Denied"
        });
}
