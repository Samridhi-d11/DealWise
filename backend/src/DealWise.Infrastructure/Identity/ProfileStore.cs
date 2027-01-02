using DealWise.Application.Accounts;
using DealWise.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DealWise.Infrastructure.Identity;

internal sealed class ProfileStore(DealWiseDbContext db, UserManager<ApplicationUser> users, TimeProvider clock)
    : IProfileStore
{
    public async Task<AccountProfile?> UpdateAsync(long userId, UpdateProfileRequest request, CancellationToken token)
    {
        var user = await db.Users.SingleOrDefaultAsync(u => u.Id == userId && u.IsActive, token);
        if (user is null) return null;
        if (request.FullName is not null) user.FullName = request.FullName.Trim();
        if (request.Mobile is not null && request.Mobile != user.PhoneNumber)
        {
            user.PhoneNumber = request.Mobile;
            user.PhoneNumberConfirmed = false;
        }
        var result = await users.UpdateAsync(user);
        return result.Succeeded ? new AccountProfile(user.FullName, user.Email!, user.PhoneNumber!) : null;
    }

    public async Task<PasswordChangeResult> ChangePasswordAsync(
        long userId, ChangePasswordRequest request, string traceId, CancellationToken token)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(token);
        var rows = await db.Users.FromSqlInterpolated(
            $"SELECT * FROM users WHERE id = {userId} AND is_active = 1 FOR UPDATE").ToListAsync(token);
        var user = rows.SingleOrDefault();
        if (user is null) return PasswordChangeResult.Conflict;

        var result = await users.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        if (!result.Succeeded && !result.Errors.Any(e => e.Code == "PasswordMismatch"))
            return PasswordChangeResult.Conflict;

        var now = clock.GetUtcNow().UtcDateTime;
        if (result.Succeeded) await RevokeSessionsAsync(userId, now, token);
        db.Add(new AuthenticationEvent
        {
            UserId = userId, EventType = AuthenticationEvent.PasswordChange, OccurredAt = now, CorrelationId = traceId,
            IsSuccessful = result.Succeeded, FailureReasonCode = result.Succeeded ? null : "PasswordMismatch"
        });
        await db.SaveChangesAsync(token);
        await transaction.CommitAsync(token);
        return result.Succeeded ? PasswordChangeResult.Changed : PasswordChangeResult.InvalidPassword;
    }

    private Task<int> RevokeSessionsAsync(long userId, DateTime now, CancellationToken token) =>
        db.Set<RefreshToken>().Where(t => t.UserId == userId && t.RevokedAt == null)
            .ExecuteUpdateAsync(update => update
                .SetProperty(t => t.RevokedAt, now)
                .SetProperty(t => t.RevocationReason, "PasswordChanged"), token);
}
