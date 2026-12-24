using DealWise.Application.Saved;
using DealWise.Domain.Products;
using DealWise.Domain.Saved;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace DealWise.Infrastructure.Saved;

internal sealed class WishlistStore(DealWiseDbContext db) : IWishlistStore
{
    private IQueryable<WishlistItem> Owned(long owner) => db.Set<WishlistItem>().Where(w => w.UserId == owner);

    public Task<WishlistProduct[]> ListAsync(long owner, CancellationToken token) =>
        (from w in Owned(owner)
         join v in db.Set<ProductVariant>() on w.ProductVariantId equals v.Id
         join p in db.Set<Product>() on v.ProductId equals p.Id
         orderby w.Id descending
         select new WishlistProduct(v.PublicId, p.Name, v.Label, DateTime.SpecifyKind(w.CreatedAt, DateTimeKind.Utc)))
        .ToArrayAsync(token);

    // Saving twice is harmless.
    public async Task<WishlistResult> SaveAsync(long owner, Guid variant, CancellationToken token)
    {
        var id = await db.Set<ProductVariant>().Where(v => v.PublicId == variant).Select(v => (long?)v.Id).SingleOrDefaultAsync(token);
        if (id is null) return WishlistResult.UnknownProduct;
        if (await Owned(owner).AnyAsync(w => w.ProductVariantId == id, token)) return WishlistResult.Saved;
        if (await Owned(owner).CountAsync(token) >= WishlistItem.Maximum) return WishlistResult.Full;
        db.Add(new WishlistItem(owner, id.Value));
        try
        {
            await db.SaveChangesAsync(token);
        }
        catch (DbUpdateException error) when (error.GetBaseException() is MySqlException { Number: 1062 }) { }
        return WishlistResult.Saved;
    }

    public async Task<bool> RemoveAsync(long owner, Guid variant, CancellationToken token)
    {
        var id = await db.Set<ProductVariant>().Where(v => v.PublicId == variant).Select(v => (long?)v.Id).SingleOrDefaultAsync(token);
        return id is not null && await Owned(owner).Where(w => w.ProductVariantId == id).ExecuteDeleteAsync(token) == 1;
    }
}
