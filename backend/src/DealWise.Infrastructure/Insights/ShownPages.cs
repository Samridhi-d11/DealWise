using DealWise.Application.Insights;
using DealWise.Application.Search;
using Microsoft.Extensions.Caching.Memory;

namespace DealWise.Infrastructure.Insights;

// The store pages a search last showed for a variant. The catalog saves only pages whose variant is confirmed,
// so without this a store such as Amazon would be on screen and its reviews never read.
public sealed class ShownPages(IMemoryCache cache)
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromHours(24);

    internal void Remember(Guid variant, StoreOffer[] offers) => cache.Set(Key(variant),
        // Offers come in ranking order, so the first page of a store is its best match.
        offers.DistinctBy(o => o.MerchantCode)
            .Select(o => new ListingPage(o.MerchantCode, o.Merchant, o.ExternalId, o.Url, o.ExactVariant)).ToArray(),
        Lifetime);

    internal ListingPage[] For(Guid variant) => cache.Get<ListingPage[]>(Key(variant)) ?? [];

    private static string Key(Guid variant) => $"shown-pages:{variant}";
}
