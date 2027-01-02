namespace DealWise.Domain.Products;

public static class VariantMatcher
{
    // Title words decide identity. A missing requested attribute stays uncertain instead of assumed.
    public static VariantMatch Compare(ProductText wanted, ProductText candidate)
    {
        if (!wanted.IsNamedBy(candidate)) return VariantMatch.Different;

        var result = VariantMatch.Exact;
        foreach (var (name, value) in wanted.Attributes.Values)
        {
            if (candidate.Attributes.Values.TryGetValue(name, out var offered))
            {
                if (offered != value) return VariantMatch.Different;
            }
            else if (!VariantAttributes.IsUsual(name, value)) result = VariantMatch.Uncertain;
        }
        return result;
    }

    // Completes a listing from its own page. Only lines that name the wanted product count,
    // and an attribute they disagree on stays unknown.
    public static ProductText Confirm(ProductText wanted, ProductText listing, IEnumerable<string> lines) =>
        lines.Select(ProductText.Parse)
            .Where(wanted.IsNamedBy)
            .ToArray() is { Length: > 0 } named
            ? listing.CompletedBy(named[0].WithAttributes(Agreed(named))) : listing;

    // Attributes the query left open and the exact matches disagree on. The user must choose one.
    public static VariantAttributes[] Choices(ProductText wanted, IEnumerable<ProductText> matches)
    {
        var options = WithPacks(matches).Select(m => m.Attributes).ToArray();
        var open = options.SelectMany(o => o.Values).Where(v => !wanted.Attributes.Values.ContainsKey(v.Key))
            .GroupBy(v => v.Key).Where(g => g.Select(v => v.Value).Distinct().Skip(1).Any())
            .Select(g => g.Key).ToHashSet();
        if (open.Count == 0) return [];
        return options.Where(o => open.Any(o.Values.ContainsKey))
            .Select(o => wanted.Attributes.With(o.Values.Where(v => open.Contains(v.Key))))
            .DistinctBy(o => o.Key).OrderBy(o => o.Label, StringComparer.Ordinal).ToArray();
    }

    // Fill in attributes that every match which mentions them agrees on.
    // The usual values are not part of the variant's key or name.
    public static VariantAttributes Resolve(ProductText wanted, IEnumerable<ProductText> matches) =>
        wanted.Attributes.With(Agreed(WithPacks(matches)).Values).WithoutUsual();

    // Once any title states a pack size, the others mean a single item and must not join that pack.
    private static ProductText[] WithPacks(IEnumerable<ProductText> texts)
    {
        var all = texts.ToArray();
        if (!all.Any(t => t.Attributes.Values.ContainsKey(VariantAttributes.Pack))) return all;
        var one = KeyValuePair.Create(VariantAttributes.Pack, VariantAttributes.Single);
        return all.Select(t => t.WithAttributes(t.Attributes.With([one]))).ToArray();
    }

    private static VariantAttributes Agreed(IEnumerable<ProductText> texts) =>
        new(texts.SelectMany(t => t.Attributes.Values).Distinct()
            .GroupBy(v => v.Key).Where(g => g.Count() == 1).Select(g => g.Single()).ToDictionary());
}
