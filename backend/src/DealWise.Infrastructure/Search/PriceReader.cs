using DealWise.Application.Prices;
using DealWise.Application.Search;
using DealWise.Domain.Memberships;
using DealWise.Domain.Prices;
using DealWise.Domain.Products;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DealWise.Infrastructure.Search;

internal sealed class PriceReader(DealWiseDbContext db, IEnumerable<IProductSource> sources) : IPriceReader
{
    private readonly bool sample = sources.Any(s => s.IsSample);

    // Sold-out prices are left out because nobody could buy at them.
    public async Task<SeenPrice[]> ReadAsync(Guid variant, DateTime since, CancellationToken token)
    {
        var rows = await (from v in db.Set<ProductVariant>()
                          join l in db.Set<MerchantListing>() on v.Id equals l.ProductVariantId
                          join m in db.Set<Merchant>() on l.MerchantId equals m.Id
                          join o in db.Set<PriceObservation>().From(sample) on l.Id equals o.MerchantListingId
                          where v.PublicId == variant && o.ObservedAt >= since && o.Availability != Availability.OutOfStock
                          select new { o.ObservedAt, o.ListedPrice, m.Name }).ToArrayAsync(token);
        return rows.Select(r => new SeenPrice(DateTime.SpecifyKind(r.ObservedAt, DateTimeKind.Utc), r.ListedPrice, r.Name)).ToArray();
    }
}
