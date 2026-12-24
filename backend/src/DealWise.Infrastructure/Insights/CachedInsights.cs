using DealWise.Application.Insights;
using Microsoft.Extensions.Caching.Memory;

namespace DealWise.Infrastructure.Insights;

// Public page data only, so one entry can serve every user. Review text is never written to the database.
public sealed class CachedInsights(ReadInsights insights, IMemoryCache cache)
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromHours(24), PartialLifetime = TimeSpan.FromMinutes(15);

    public bool IsAvailable => insights.IsAvailable;

    public async Task<ProductInsights> ExecuteAsync(Guid variant, CancellationToken token)
    {
        var key = $"insights:{variant}";
        if (cache.TryGetValue(key, out ProductInsights? saved)) return saved!;
        var result = await insights.ExecuteAsync(variant, token);
        if (result.Stores.Length > 0)
            cache.Set(key, result, result.Stores.All(s => s.WasRead) ? Lifetime : PartialLifetime);
        return result;
    }
}
