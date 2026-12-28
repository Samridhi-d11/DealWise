using DealWise.Application.Insights;
using Microsoft.Extensions.Caching.Memory;

namespace DealWise.Infrastructure.Insights;

// Public page data only, so one entry can serve every user. Review text is never written to the database.
public sealed class CachedInsights(IListingPages listings, ReadInsights insights, IMemoryCache cache)
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromHours(24), PartialLifetime = TimeSpan.FromMinutes(15);

    public bool IsAvailable => insights.IsAvailable;

    public async Task<ProductInsights> ExecuteAsync(Guid variant, CancellationToken token)
    {
        var pages = await listings.ReadAsync(variant, token);
        // A later search can show more stores, so the pages are part of the key.
        var key = $"insights:{variant}:" + string.Join('|', pages.Select(p => p.Url).Order(StringComparer.Ordinal));
        if (cache.TryGetValue(key, out ProductInsights? saved)) return saved!;
        var result = await insights.ExecuteAsync(pages, token);
        if (result.Stores.Length > 0)
            cache.Set(key, result, result.Stores.All(s => s.WasRead) ? Lifetime : PartialLifetime);
        return result;
    }
}
