using DealWise.Application.Insights;
using DealWise.Application.Search;
using DealWise.Domain.Memberships;
using DealWise.Domain.Products;
using DealWise.Infrastructure.Persistence;
using DealWise.Infrastructure.Search;
using Microsoft.EntityFrameworkCore;

namespace DealWise.Infrastructure.Insights;

internal sealed class ListingPages(DealWiseDbContext db, IEnumerable<IProductSource> sources, ShownPages shown)
    : IListingPages
{
    private const int MaximumPages = 6;
    private const string BestReviews = "AMAZON";
    private readonly bool _sample = sources.Any(s => s.IsSample);

    // The pages now on screen, then the page saved most recently for each other store.
    public async Task<ListingPage[]> ReadAsync(Guid variant, CancellationToken token)
    {
        var rows = await (from o in db.Set<PriceObservation>().From(_sample)
                          join l in db.Set<MerchantListing>() on o.MerchantListingId equals l.Id
                          join v in db.Set<ProductVariant>() on l.ProductVariantId equals v.Id
                          join m in db.Set<Merchant>() on l.MerchantId equals m.Id
                          where v.PublicId == variant && m.IsActive
                          group o.ObservedAt by new { m.Code, m.Name, l.ExternalId, l.ProductUrl } into page
                          select new { page.Key, Seen = page.Max() }).ToArrayAsync(token);
        var saved = rows.OrderByDescending(r => r.Seen)
            .Select(r => new ListingPage(r.Key.Code, r.Key.Name, r.Key.ExternalId, r.Key.ProductUrl, true));
        return shown.For(variant).Concat(saved).DistinctBy(p => p.MerchantCode)
            .OrderByDescending(p => p.MerchantCode == BestReviews).Take(MaximumPages).ToArray();
    }
}
