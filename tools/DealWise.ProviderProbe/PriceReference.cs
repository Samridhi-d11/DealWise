using System.Globalization;
using System.Text.RegularExpressions;

namespace DealWise.ProviderProbe;

// Display-only context for the fixed S25 probe. Never populate Deal.Price with an estimate.
internal sealed class PriceReference
{
    private readonly Dictionary<string, decimal> _prices = new();

    public static PriceReference From(IEnumerable<Deal> deals)
    {
        var reference = new PriceReference();
        var stores = deals.Where(d => d.Price > 0 && MatchesTarget(d.Title))
            .GroupBy(d => RetailerScope.CanonicalName(d.Merchant));
        foreach (var store in stores)
        {
            var quotes = store.Select(d => d.Price!.Value).Distinct().ToArray();
            if (store.Key != null && quotes.Length == 1)
                reference._prices.Add(store.Key, quotes[0]);
        }
        return reference;
    }

    public string Describe(Deal deal)
    {
        var current = RetailerScope.CanonicalName(deal.Merchant);
        var others = _prices.Where(pair => pair.Key != current).Select(pair => pair.Value).ToArray();
        if (current == null || others.Length < 2 || !MatchesTarget(deal.Title))
            return "price unknown — check retailer";

        var average = others.Average().ToString("N2", CultureInfo.GetCultureInfo("en-IN"));
        return $"Store price unavailable · ₹{average} average across {others.Length} other stores";
    }

    private static bool MatchesTarget(string title)
    {
        var text = title.ToLowerInvariant();
        return Regex.IsMatch(text, @"\bs25\b(?!\s*\+)") &&
               Regex.IsMatch(text, @"\b12\s*gb\b") &&
               Regex.IsMatch(text, @"\b256\s*gb\b") &&
               Regex.IsMatch(text, @"\bmint\b") &&
               !Regex.IsMatch(text, @"\b(ultra|plus|edge|fe|refurbished|renewed|used|case|cover|bundle"
                   + @"|128\s*gb|512\s*gb)\b");
    }
}
