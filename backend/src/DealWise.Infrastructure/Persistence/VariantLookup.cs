using DealWise.Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace DealWise.Infrastructure.Persistence;

internal static class VariantLookup
{
    // Null means the public id names no saved variant.
    internal static Task<long?> FindVariantIdAsync(this DealWiseDbContext db, Guid variant, CancellationToken token) =>
        db.Set<ProductVariant>().Where(v => v.PublicId == variant).Select(v => (long?)v.Id)
            .SingleOrDefaultAsync(token);
}
