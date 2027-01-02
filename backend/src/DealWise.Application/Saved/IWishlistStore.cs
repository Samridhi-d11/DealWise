namespace DealWise.Application.Saved;

public interface IWishlistStore
{
    Task<WishlistProduct[]> ListAsync(long owner, CancellationToken token);
    Task<WishlistResult> SaveAsync(long owner, Guid variant, CancellationToken token);
    Task<bool> RemoveAsync(long owner, Guid variant, CancellationToken token);
}
