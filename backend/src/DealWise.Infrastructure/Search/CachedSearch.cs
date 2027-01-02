using DealWise.Application.Search;
using DealWise.Infrastructure.Insights;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace DealWise.Infrastructure.Search;

// Public listing data only, so one entry can serve every user. ObservedAt keeps the original time.
public sealed class CachedSearch(SearchProducts search, SuggestSearch suggest, ShownPages shown, IMemoryCache cache,
    ILogger<CachedSearch> logger)
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(15), BackupLifetime = TimeSpan.FromHours(24);

    public bool IsAvailable => search.IsAvailable;

    public async Task<SearchResult?> ExecuteAsync(string input, bool isSaved, CancellationToken token)
    {
        var words = input.ToLowerInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var key = (isSaved ? "saved-search:" : "search:") + string.Join(' ', words);
        if (cache.TryGetValue(key, out SearchResult? saved)) return saved;
        try
        {
            return await RefreshAsync(key, input, isSaved, token);
        }
        catch (SourceUnavailableException error)
            when (cache.TryGetValue(BackupKey(key), out SearchResult? backup) && backup is not null)
        {
            logger.LogWarning("Product search failed, so an earlier answer is shown: {Reason}", error.Message);
            return backup with { IsOutdated = true };
        }
    }

    private async Task<SearchResult?> RefreshAsync(string key, string input, bool isSaved, CancellationToken token)
    {
        var result = await search.ExecuteAsync(input, isSaved, token);
        if (result is { Offers.Length: 0, Choices.Length: 0 })
            result = result with { Suggestion = await suggest.ExecuteAsync(input, token) };
        if (result is { VariantId: { } variant }) shown.Remember(variant, result.Offers);
        if (result is not null) cache.Set(key, result, Lifetime);
        if (result is { Offers.Length: > 0 }) cache.Set(BackupKey(key), result, BackupLifetime);
        return result;
    }

    private static string BackupKey(string key) => "backup:" + key;
}
