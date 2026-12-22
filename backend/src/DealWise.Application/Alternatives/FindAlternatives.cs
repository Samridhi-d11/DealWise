using DealWise.Application.Savings;
using DealWise.Domain.Products;

namespace DealWise.Application.Alternatives;

// Uses prices DealWise already saw today, so opening this section never spends a provider credit.
public sealed class FindAlternatives(IAlternativeReader reader, TimeProvider clock)
{
    private const int Maximum = 3;

    public async Task<Alternative[]> ExecuteAsync(Guid variant, CancellationToken token)
    {
        var since = clock.GetUtcNow().UtcDateTime - CompareSavings.Freshness;
        var chosen = (await reader.CurrentAsync(variant, since, token)).MinBy(l => l.Total);
        if (chosen is null) return [];
        var wanted = Describe(chosen);
        return (await reader.OthersAsync(chosen, since, token)).GroupBy(l => l.ProductId)
            .Select(product => product.Where(l => wanted.Matches(Describe(l))).MinBy(l => l.Total)).OfType<AlternativeListing>()
            .OrderBy(l => l.Total).ThenBy(l => l.Product, StringComparer.Ordinal).Take(Maximum)
            .Select(l => new Alternative(l.VariantId, l.Product, l.Variant, l.Merchant, l.Total, l.Total - chosen.Total,
                wanted.Specification, l.Rating, l.RatingCount, l.ObservedAt)).ToArray();
    }

    private static Comparable Describe(AlternativeListing l) => new(l.VariantId, l.ProductId, l.VariantKey, l.Title, l.Total);
}
