using DealWise.Domain.Products;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DealWise.Infrastructure.Search;

// Development only. Off unless PriceHistory:Sample is set.
public sealed record SampleHistorySettings(bool Enabled);

// Invented earlier prices so the chart can be reviewed. They have their own provider code, so savings
// and wishlists never read them.
internal static class SampleHistory
{
    internal const string Provider = "DEMO";
    private const int Days = 180, Step = 3;

    internal static async Task AddMissingAsync(DealWiseDbContext db, Guid variant, DateTime now,
        CancellationToken token)
    {
        var rows = await (from v in db.Set<ProductVariant>()
                          join l in db.Set<MerchantListing>() on v.Id equals l.ProductVariantId
                          join o in db.Set<PriceObservation>().From(false) on l.Id equals o.MerchantListingId
                          where v.PublicId == variant
                              && !db.Set<PriceObservation>().Any(x =>
                                  x.MerchantListingId == l.Id && x.Provider == Provider)
                          select new { l.Id, o.ListedPrice, o.ObservedAt }).ToArrayAsync(token);
        foreach (var latest in rows.GroupBy(r => r.Id).Select(g => g.MaxBy(r => r.ObservedAt)!))
            db.AddRange(Earlier(latest.Id, latest.ListedPrice, now));
        await db.SaveChangesAsync(token);
    }

    // The newest invented point is two days old, so it never counts as a current price.
    // Prices follow a slow wave of 4% and were slightly higher long ago.
    internal static IEnumerable<PriceObservation> Earlier(long listing, decimal price, DateTime now) =>
        Enumerable.Range(0, Days / Step).Select(i => 2 + i * Step).Select(age => new PriceObservation(listing, Provider,
            Math.Round(price * (1 + (decimal)(0.04 * Math.Sin(age / 17.0 + listing) + 0.0003 * age)) / 10) * 10,
            null, Availability.Unknown, now.AddDays(-age)));
}
