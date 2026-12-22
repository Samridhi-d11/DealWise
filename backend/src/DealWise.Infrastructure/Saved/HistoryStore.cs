using DealWise.Application.Saved;
using DealWise.Domain.Saved;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace DealWise.Infrastructure.Saved;

internal sealed class HistoryStore(DealWiseDbContext db, TimeProvider clock) : IHistoryStore
{
    private IQueryable<SearchRecord> Owned(long owner) => db.Set<SearchRecord>().Where(r => r.UserId == owner);

    public Task<HistoryEntry[]> ListAsync(long owner, CancellationToken token) =>
        Owned(owner).OrderByDescending(r => r.SearchedAt).ThenByDescending(r => r.Id).Take(SearchRecord.Maximum)
            .Select(r => new HistoryEntry(r.PublicId, r.Query, DateTime.SpecifyKind(r.SearchedAt, DateTimeKind.Utc)))
            .ToArrayAsync(token);

    public async Task RecordAsync(long owner, string query, CancellationToken token)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var saved = await Owned(owner).SingleOrDefaultAsync(r => r.Query == query, token);
        if (saved is null) db.Add(new SearchRecord(owner, query, now));
        else saved.Repeat(now);
        try
        {
            await db.SaveChangesAsync(token);
        }
        // The same search arrived twice, or the entry was deleted meanwhile. Either way there is nothing to add.
        catch (DbUpdateException error) when (error is DbUpdateConcurrencyException
            || error.GetBaseException() is MySqlException { Number: 1062 })
        {
            return;
        }
        var old = await Owned(owner).OrderByDescending(r => r.SearchedAt).ThenByDescending(r => r.Id)
            .Skip(SearchRecord.Maximum).Take(SearchRecord.Maximum).Select(r => r.Id).ToArrayAsync(token);
        if (old.Length > 0) await Owned(owner).Where(r => old.Contains(r.Id)).ExecuteDeleteAsync(token);
    }

    public async Task<bool> RemoveAsync(long owner, Guid id, CancellationToken token) =>
        await Owned(owner).Where(r => r.PublicId == id).ExecuteDeleteAsync(token) == 1;

    public Task ClearAsync(long owner, CancellationToken token) => Owned(owner).ExecuteDeleteAsync(token);
}
