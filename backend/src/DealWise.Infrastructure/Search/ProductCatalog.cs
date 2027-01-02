using DealWise.Application.Search;
using DealWise.Domain.Memberships;
using DealWise.Domain.Products;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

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
        PriceSnapshot snapshot, CancellationToken token)
    {
        try
        {
            return await SaveAsync(product, attributes, snapshot, token);
        }
        catch (DbUpdateException error) when (error.IsDuplicateKey())
        {
            // Another search created the same product first. The second pass finds those rows.
            db.ChangeTracker.Clear();
            return await SaveAsync(product, attributes, snapshot, token);
        }
    }

    public async Task<Guid?> FindAsync(ProductText product, VariantAttributes attributes, CancellationToken token)
    {
        var key = attributes.Key;
        return await (from p in db.Set<Product>()
                      join v in db.Set<ProductVariant>() on p.Id equals v.ProductId
                      where p.ProductKey == product.ProductKey && v.VariantKey == key
                      select (Guid?)v.PublicId).SingleOrDefaultAsync(token);
    }

    private async Task<Guid> SaveAsync(ProductText text, VariantAttributes attributes,
        PriceSnapshot snapshot, CancellationToken token)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(token);
        var priced = snapshot.Listings.Where(l => l.Price is not null).ToArray();
        var known = await KnownAsync(priced, token);
        var variant = await OwnerAsync(text, attributes, known, token)
            ?? await AddVariantAsync(text, attributes, token);
        await AddPricesAsync(variant.Id, priced, known, snapshot, token);
        await transaction.CommitAsync(token);
        return variant.PublicId;
    }

    // The unique index starts with the store, so both columns are needed to use it.
    private Task<List<MerchantListing>> KnownAsync(FoundListing[] listings, CancellationToken token)
    {
        var stores = listings.Select(l => l.Link.Store.Id).Distinct().ToArray();
        var ids = listings.Select(l => l.Link.ExternalId).ToArray();
        return db.Set<MerchantListing>()
            .Where(l => stores.Contains(l.MerchantId) && ids.Contains(l.ExternalId)).ToListAsync(token);
    }

    // The same store pages with the same attributes are the same item, however the search was worded.
    private async Task<ProductVariant?> OwnerAsync(ProductText text, VariantAttributes attributes,
        List<MerchantListing> known, CancellationToken token)
    {
        var key = attributes.Key;
        var ids = known.Select(l => l.ProductVariantId).Distinct().ToArray();
        var owners = await (from v in db.Set<ProductVariant>()
                            join p in db.Set<Product>() on v.ProductId equals p.Id
                            where ids.Contains(v.Id) && v.VariantKey == key
                            orderby v.Id
                            select new { Variant = v, p.ProductKey }).ToArrayAsync(token);
        return owners.OrderByDescending(o => o.ProductKey == text.ProductKey)
            .FirstOrDefault(o => text.IsRewordingOf(o.ProductKey))?.Variant;
    }

    private async Task<ProductVariant> AddVariantAsync(ProductText text, VariantAttributes attributes,
        CancellationToken token)
    {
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
        return variant;
    }

    private async Task AddPricesAsync(long variantId, FoundListing[] priced, List<MerchantListing> known,
        PriceSnapshot snapshot, CancellationToken token)
    {
        var (_, provider, observedAt) = snapshot;
        var rows = priced.Select(found => (found, row: Find(known, found.Link) ?? Track(found, variantId)))
            // One page can switch between variants. Keep its history with the variant it was first matched to.
            .Where(x => x.row.ProductVariantId == variantId)
            .DistinctBy(x => (x.row.MerchantId, x.row.ExternalId)).ToArray();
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
            if (known.TryGetValue(listing, out var saved))
                saved.Update(provider, rating.Value, rating.Count, observedAt);
            else db.Add(new ListingRating(listing, provider, rating.Value, rating.Count, observedAt));
        }
    }

    private static MerchantListing? Find(List<MerchantListing> known, StoreLink link) =>
        known.SingleOrDefault(l => l.MerchantId == link.Store.Id && l.ExternalId == link.ExternalId);

    private MerchantListing Track(FoundListing found, long variantId) => db.Add(new MerchantListing(
        found.Link.Store.Id, variantId, found.Link.ExternalId, found.Link.Url, found.Title)).Entity;
}
