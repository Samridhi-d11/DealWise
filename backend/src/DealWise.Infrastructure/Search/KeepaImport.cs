using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using DealWise.Domain.Products;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DealWise.Infrastructure.Search;

// Remembers listings Keepa was already asked about, so an empty answer is not paid for twice in one run.
public sealed class KeepaAsked
{
    internal ConcurrentDictionary<long, bool> Listings { get; } = new();
}

// Saves one price per day for each Amazon listing of a variant, once.
public sealed partial class KeepaImport(DealWiseDbContext db, KeepaPrices keepa, KeepaAsked asked)
{
    internal async Task AddMissingAsync(Guid variant, DateTime since, DateTime now, CancellationToken token)
    {
        var listings = await (from v in db.Set<ProductVariant>()
                              join l in db.Set<MerchantListing>() on v.Id equals l.ProductVariantId
                              where v.PublicId == variant
                                  && !db.Set<PriceObservation>().Any(o => o.MerchantListingId == l.Id
                                      && o.Provider == KeepaPrices.Name)
                              select new { l.Id, l.ProductUrl }).ToArrayAsync(token);
        foreach (var listing in listings)
        {
            var asin = Asin().Match(listing.ProductUrl);
            if (!asin.Success || !asked.Listings.TryAdd(listing.Id, true)) continue;
            var changes = await keepa.ReadAsync(asin.Groups[1].Value, token);
            db.AddRange(Daily(listing.Id, changes, since, now));
        }
        await db.SaveChangesAsync(token);
    }

    // Stops two days back: only a price seen by a search counts as current.
    internal static IEnumerable<PriceObservation> Daily(long listing, (DateTime At, decimal? Price)[] changes,
        DateTime since, DateTime now)
    {
        var next = 0;
        decimal? price = null;
        for (var day = since.Date.AddDays(1).AddHours(6); day <= now.AddDays(-2); day = day.AddDays(1))
        {
            while (next < changes.Length && changes[next].At <= day) price = changes[next++].Price;
            if (price is { } seen)
                yield return new PriceObservation(listing, KeepaPrices.Name, seen, null, Availability.Unknown, day);
        }
    }

    [GeneratedRegex(@"^https://www\.amazon\.in/(?:[^?#]*/)?(?:dp|gp/product)/([A-Z0-9]{10})(?:[/?#]|$)")]
    private static partial Regex Asin();
}
