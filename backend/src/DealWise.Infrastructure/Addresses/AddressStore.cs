using DealWise.Application.Addresses;
using DealWise.Domain.Accounts;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DealWise.Infrastructure.Addresses;

internal sealed class AddressStore(DealWiseDbContext db) : IAddressStore
{
    public async Task<AddressChange> WriteAsync(long owner,
        Func<IReadOnlyList<UserAddress>, AddressChange> decide, CancellationToken token)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(token);
        var account = await db.Users.FromSqlInterpolated(
            $"SELECT * FROM users WHERE id = {owner} AND is_active = 1 FOR UPDATE").AsNoTracking().ToListAsync(token);
        if (account.Count == 0) return AddressChange.Missing;

        // Read after the owner lock so concurrent writers always compare against committed addresses.
        var rows = await db.Set<UserAddress>().Where(a => a.UserId == owner).ToListAsync(token);
        var change = decide(rows);
        if (change.Error is not null) return change;

        if (change.Remove is not null) db.Remove(change.Remove);
        if (change.Promote)
        {
            // Release the generated unique key before assigning it to a different row.
            if (change.Remove is null) rows.SingleOrDefault(a => a.IsDefault)?.RemoveDefault();
            await db.SaveChangesAsync(token);
            change.Saved!.SetAsDefault();
        }
        if (change.Add) db.Add(change.Saved!);
        await db.SaveChangesAsync(token);
        await transaction.CommitAsync(token);
        return change;
    }
}
