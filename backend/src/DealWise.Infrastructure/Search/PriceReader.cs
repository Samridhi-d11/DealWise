using DealWise.Application.Prices;
using DealWise.Application.Search;
using DealWise.Domain.Memberships;
using DealWise.Domain.Prices;
using DealWise.Domain.Products;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DealWise.Infrastructure.Search;

internal sealed class PriceReader(DealWiseDbContext db, IEnumerable<IProductSource> sources,
    SampleHistorySettings demo, TimeProvider clock, KeepaImport? keepa = null) : IPriceReader
{
    private readonly bool _sample = sources.Any(s => s.IsSample);

    // Live prices plus imported ones. Invented prices appear only where no real imported history exists.
    private async Task<IQueryable<PriceObservation>> RealAsync(Guid variant, DateTime since, CancellationToken token)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        if (keepa is not null) await keepa.AddMissingAsync(variant, since, now, token);
        var imported = await (from v in db.Set<ProductVariant>()
                              join l in db.Set<MerchantListing>() on v.Id equals l.ProductVariantId
                              join o in db.Set<PriceObservation>() on l.Id equals o.MerchantListingId
                              where v.PublicId == variant && o.Provider == KeepaPrices.Name
                              select o.Id).AnyAsync(token);
        var invented = demo.Enabled && !imported;
        if (invented) await SampleHistory.AddMissingAsync(db, variant, now, token);
        return db.Set<PriceObservation>().Where(o => o.Provider != SampleSource.Name
            && (invented || o.Provider != SampleHistory.Provider));
    }

    // Sold-out prices are left out because nobody could buy at them.
    public async Task<SeenPrice[]> ReadAsync(Guid variant, DateTime since, CancellationToken token)
    {
        var observations = _sample ? db.Set<PriceObservation>().From(true)
            : await RealAsync(variant, since, token);
        var rows = await (from v in db.Set<ProductVariant>()
                          join l in db.Set<MerchantListing>() on v.Id equals l.ProductVariantId
                          join m in db.Set<Merchant>() on l.MerchantId equals m.Id
                          join o in observations on l.Id equals o.MerchantListingId
                          where v.PublicId == variant && o.ObservedAt >= since
                              && o.Availability != Availability.OutOfStock
                          select new { o.ObservedAt, o.ListedPrice, m.Name, o.Provider }).ToArrayAsync(token);
        return rows.Select(r => new SeenPrice(DateTime.SpecifyKind(r.ObservedAt, DateTimeKind.Utc), r.ListedPrice,
            r.Name, r.Provider == SampleHistory.Provider)).ToArray();
    }
}
