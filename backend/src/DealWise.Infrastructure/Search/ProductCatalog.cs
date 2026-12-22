using DealWise.Application.Search;
using DealWise.Domain.Memberships;
using DealWise.Domain.Products;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace DealWise.Infrastructure.Search;

internal sealed class ProductCatalog(DealWiseDbContext db) : IProductCatalog
{
    public Task<Store[]> StoresAsync(CancellationToken token) =>
        (from d in db.Set<MerchantDomain>()
         join m in db.Set<Merchant>() on d.MerchantId equals m.Id
         where m.IsActive
         orderby d.Id
         select new Store(m.Id, m.Code, m.Name, d.Hostname, d.PathPrefix)).ToArrayAsync(token);

    public async Task<Guid> RecordAsync(ProductText product, VariantAttributes attributes,
        IReadOnlyList<FoundListing> listings, string provider, DateTime observedAt, CancellationToken token)
    {
        try
        {
            return await SaveAsync(product, attributes, listings, provider, observedAt, token);
        }
        catch (DbUpdateException error) when (error.GetBaseException() is MySqlException { Number: 1062 })
        {
            // Another search created the same product first. The second pass finds those rows.
            db.ChangeTracker.Clear();
            return await SaveAsync(product, attributes, listings, provider, observedAt, token);
        }
    }

    private async Task<Guid> SaveAsync(ProductText text, VariantAttributes attributes,
        IReadOnlyList<FoundListing> listings, string provider, DateTime observedAt, CancellationToken token)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(token);
        var product = await db.Set<Product>().SingleOrDefaultAsync(p => p.ProductKey == text.ProductKey, token);
        if (product is null)
        {
            db.Add(product = new Product(text.ProductKey, text.Name));
            await db.SaveChangesAsync(token);
        }
        var key = attributes.Key;
        var variant = await db.Set<ProductVariant>()
            .SingleOrDefaultAsync(v => v.ProductId == product.Id && v.VariantKey == key, token);
        if (variant is null)
        {
            db.Add(variant = new ProductVariant(product.Id, key, attributes.Label));
            await db.SaveChangesAsync(token);
        }
        await AddPricesAsync(variant.Id, listings.Where(l => l.Price is not null).ToArray(), provider, observedAt, token);
        await transaction.CommitAsync(token);
        return variant.PublicId;
    }

    private async Task AddPricesAsync(long variantId, FoundListing[] listings, string provider,
        DateTime observedAt, CancellationToken token)
    {
        var ids = listings.Select(l => l.Link.ExternalId).ToArray();
        var known = await db.Set<MerchantListing>().Where(l => ids.Contains(l.ExternalId)).ToListAsync(token);
        var rows = listings.Select(found => (found, row: known.SingleOrDefault(l =>
            l.MerchantId == found.Link.Store.Id && l.ExternalId == found.Link.ExternalId)
            ?? Track(new MerchantListing(found.Link.Store.Id, variantId, found.Link.ExternalId, found.Link.Url, found.Title))))
            // One page can switch between variants. Keep its history with the variant it was first matched to.
            .Where(x => x.row.ProductVariantId == variantId).DistinctBy(x => (x.row.MerchantId, x.row.ExternalId)).ToArray();
        await db.SaveChangesAsync(token);
        db.AddRange(rows.Select(x => new PriceObservation(x.row.Id, provider, x.found.Price!.Value,
            x.found.DeliveryCharge, x.found.Availability, observedAt)));
        await AddRatingsAsync(rows.Where(x => x.found.Rating is not null)
            .Select(x => (x.row.Id, x.found.Rating!)).ToArray(), provider, observedAt, token);
        await db.SaveChangesAsync(token);
    }

    private async Task AddRatingsAsync((long Listing, FoundRating Rating)[] found, string provider,
        DateTime observedAt, CancellationToken token)
    {
        var ids = found.Select(f => f.Listing).ToArray();
        var known = await db.Set<ListingRating>().Where(r => ids.Contains(r.MerchantListingId))
            .ToDictionaryAsync(r => r.MerchantListingId, token);
        foreach (var (listing, rating) in found)
        {
            if (known.TryGetValue(listing, out var saved)) saved.Update(provider, rating.Value, rating.Count, observedAt);
            else db.Add(new ListingRating(listing, provider, rating.Value, rating.Count, observedAt));
        }
    }

    private MerchantListing Track(MerchantListing listing) => db.Add(listing).Entity;
}
