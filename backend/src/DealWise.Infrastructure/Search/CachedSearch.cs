using DealWise.Application.Search;
using Microsoft.Extensions.Caching.Memory;

namespace DealWise.Infrastructure.Search;

// Public listing data only, so one entry can serve every user. ObservedAt keeps the original time.
public sealed class CachedSearch(SearchProducts search, SuggestSearch suggest, IMemoryCache cache)
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(15);

    public bool IsAvailable => search.IsAvailable;

    public async Task<SearchResult?> ExecuteAsync(string input, CancellationToken token)
    {
        var key = "search:" + string.Join(' ', input.ToLowerInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        if (cache.TryGetValue(key, out SearchResult? saved)) return saved;
        var result = await search.ExecuteAsync(input, token);
        if (result is { Offers.Length: 0, Choices.Length: 0 })
            result = result with { Suggestion = await suggest.ExecuteAsync(input, token) };
        if (result is not null) cache.Set(key, result, Lifetime);
        return result;
    }
}
