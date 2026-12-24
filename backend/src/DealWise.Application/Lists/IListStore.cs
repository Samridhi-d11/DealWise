namespace DealWise.Application.Lists;

// Every method is scoped to the owner. Another user's list looks missing.
public interface IListStore
{
    Task<ListSummary[]> ListAsync(long owner, CancellationToken token);
    Task<ListDetails?> ReadAsync(long owner, Guid list, CancellationToken token);
    Task<Guid?> CreateAsync(long owner, ListInput input, CancellationToken token);
    Task<ListResult> UpdateAsync(long owner, Guid list, ListInput input, CancellationToken token);
    Task<bool> DeleteAsync(long owner, Guid list, CancellationToken token);
    Task<ListResult> AddItemAsync(long owner, Guid list, ItemInput input, CancellationToken token);
    Task<ListResult> ChangeItemAsync(long owner, Guid list, Guid variant, int quantity, CancellationToken token);
    Task<bool> RemoveItemAsync(long owner, Guid list, Guid variant, CancellationToken token);
}
