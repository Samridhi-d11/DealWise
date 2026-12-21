using DealWise.Domain.Shared;
using DealWise.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DealWise.Infrastructure.Persistence;

internal sealed class AuditSaveChangesInterceptor(TimeProvider clock) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData data, InterceptionResult<int> result)
    {
        StampChanges(data.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData data, InterceptionResult<int> result, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        StampChanges(data.Context);
        return ValueTask.FromResult(result);
    }

    private void StampChanges(DbContext? context)
    {
        if (context is null) return;

        var now = clock.GetUtcNow().UtcDateTime;
        foreach (var user in context.ChangeTracker.Entries<ApplicationUser>())
        {
            if (user.State == EntityState.Added)
                user.Property(u => u.CreatedAt).CurrentValue = now;
            else if (user.State == EntityState.Modified)
            {
                user.Property(u => u.CreatedAt).IsModified = false;
                user.Property(u => u.UpdatedAt).CurrentValue = now;
            }
        }

        foreach (var entry in context.ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Property(entity => entity.CreatedAt).CurrentValue = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(entity => entity.CreatedAt).IsModified = false;
                entry.Property(entity => entity.CreatedBy).IsModified = false;
                entry.Property(entity => entity.UpdatedAt).CurrentValue = now;
            }
        }
    }
}
