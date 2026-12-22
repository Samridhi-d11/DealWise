namespace DealWise.Domain.Products;

public static class VariantMatcher
{
    // Title words decide identity. A missing requested attribute stays uncertain instead of assumed.
    public static VariantMatch Compare(ProductText wanted, ProductText candidate)
    {
        var words = candidate.Model.ToHashSet(StringComparer.Ordinal);
        if (!wanted.Model.All(words.Contains) || !wanted.Markers.SetEquals(candidate.Markers))
            return VariantMatch.Different;

        var result = VariantMatch.Exact;
        foreach (var (name, value) in wanted.Attributes.Values)
        {
            if (!candidate.Attributes.Values.TryGetValue(name, out var offered)) result = VariantMatch.Uncertain;
            else if (offered != value) return VariantMatch.Different;
        }
        return result;
    }

    // Completes a listing from its own page. Only lines that name the wanted product count,
    // and an attribute they disagree on stays unknown.
    public static ProductText Confirm(ProductText wanted, ProductText listing, IEnumerable<string> lines) =>
        lines.Select(ProductText.Parse)
            .Where(line => wanted.Model.All(line.Model.Contains) && wanted.Markers.SetEquals(line.Markers))
            .ToArray() is { Length: > 0 } named
            ? listing.CompletedBy(named[0].WithAttributes(Agreed(named))) : listing;

    // Attributes the query left open and the exact matches disagree on. The user must choose one.
    public static VariantAttributes[] Choices(ProductText wanted, IEnumerable<ProductText> matches)
    {
        var options = matches.Select(m => m.Attributes).ToArray();
        var open = options.SelectMany(o => o.Values).Where(v => !wanted.Attributes.Values.ContainsKey(v.Key))
            .GroupBy(v => v.Key).Where(g => g.Select(v => v.Value).Distinct().Skip(1).Any())
            .Select(g => g.Key).ToHashSet();
        if (open.Count == 0) return [];
        return options.Where(o => open.Any(o.Values.ContainsKey))
            .Select(o => wanted.Attributes.With(o.Values.Where(v => open.Contains(v.Key))))
            .DistinctBy(o => o.Key).OrderBy(o => o.Label, StringComparer.Ordinal).ToArray();
    }

    // Fill in attributes that every match which mentions them agrees on.
    public static VariantAttributes Resolve(ProductText wanted, IEnumerable<ProductText> matches) =>
        wanted.Attributes.With(Agreed(matches).Values);

    private static VariantAttributes Agreed(IEnumerable<ProductText> texts) =>
        new(texts.SelectMany(t => t.Attributes.Values).Distinct()
            .GroupBy(v => v.Key).Where(g => g.Count() == 1).Select(g => g.Single()).ToDictionary());
}
