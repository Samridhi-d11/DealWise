using DealWise.Application.PostalCodes;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace DealWise.Infrastructure.PostalCodes;

public sealed class CachedPostalCodeProvider(PostalCodeClient client, IMemoryCache cache,
    IOptions<PostalCodeOptions> options) : IPostalCodeProvider
{
    public async Task<PostalCodeResult?> LookupAsync(string pin, CancellationToken token)
    {
        var key = "postal:" + pin;
        if (cache.TryGetValue(key, out PostalCodeResult? existing)) return existing;
        var found = await client.LookupAsync(pin, token);
        if (found is { Suggestions.Length: > 0 })
            cache.Set(key, found, TimeSpan.FromHours(options.Value.CacheDurationHours));
        return found;
    }
}
