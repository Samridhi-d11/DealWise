namespace DealWise.Application.Saved;

public interface IHistoryStore
{
    Task<HistoryEntry[]> ListAsync(long owner, CancellationToken token);
    Task RecordAsync(long owner, string query, CancellationToken token);
    Task<bool> RemoveAsync(long owner, Guid id, CancellationToken token);
    Task ClearAsync(long owner, CancellationToken token);
}
