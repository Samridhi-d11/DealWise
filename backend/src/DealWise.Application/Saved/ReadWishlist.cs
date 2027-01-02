using DealWise.Application.Savings;

namespace DealWise.Application.Saved;

public sealed class ReadWishlist(IWishlistStore store, ISavingsReader reader, TimeProvider clock)
{
    public async Task<WishlistEntry[]> ExecuteAsync(long owner, CancellationToken token)
    {
        var saved = await store.ListAsync(owner, token);
        var since = clock.GetUtcNow().UtcDateTime - CompareSavings.Freshness;
        var variants = saved.Select(s => s.VariantId).ToArray();
        var prices = (await reader.PricesAsync(variants, since, token)).ToLookup(p => p.VariantId);
        return saved.Select(item =>
        {
            var best = prices[item.VariantId].MinBy(p => (!p.IsComplete, p.KnownTotal));
            return new WishlistEntry(item.VariantId, item.Product, item.Variant, item.SavedAt,
                best?.KnownTotal, best?.Merchant, best?.ObservedAt, best?.IsComplete ?? true);
        }).ToArray();
    }
}
