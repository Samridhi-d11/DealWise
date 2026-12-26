using System.Globalization;
using System.Text.RegularExpressions;
using DealWise.Domain.Products;

namespace DealWise.Application.Search;

// Decides whether a store quote belongs to one listing. One store can quote several prices for the same title.
public static partial class QuoteEvidence
{
    private const int LongestHeading = 200;

    public sealed record Proof(decimal Price, ProductText Text);

    public static Proof? Find(ProductText wanted, ProductText listing, IEnumerable<StoreQuote> quotes, string? page)
    {
        var usable = quotes.Select(q => (q.Price, Match: VariantMatcher.Compare(wanted, ProductText.Parse(q.Title))))
            .Where(q => q.Match != VariantMatch.Different).ToArray();
        var shown = usable.Select(q => q.Price).Distinct()
            .Select(price => Heading(wanted, page ?? string.Empty, price) is { } heading
                ? new Proof(price, listing.CompletedBy(heading)) : null).OfType<Proof>().Take(2).ToArray();
        if (shown.Length > 0) return shown.Length == 1 ? shown[0] : null;

        // Without the page, only one undisputed price with a complete title is enough.
        return usable.DistinctBy(q => q.Price).Take(2).ToArray() is [{ Match: VariantMatch.Exact } only]
            ? new Proof(only.Price, listing) : null;
    }

    // The product name directly before the same amount. Pages may arrive as one long line.
    private static ProductText? Heading(ProductText wanted, string page, decimal price)
    {
        var name = new Regex($@"(?<!\w){string.Join(@"\W+", wanted.Model.Select(Regex.Escape))}(?!\w)",
            RegexOptions.IgnoreCase | RegexOptions.RightToLeft, TimeSpan.FromSeconds(1));
        return Amount().Matches(page).Where(m => decimal.TryParse(m.Groups[1].Value, NumberStyles.Number,
                CultureInfo.InvariantCulture, out var amount) && amount == price)
            .Select(m => page[Math.Max(0, m.Index - LongestHeading)..m.Index])
            .Select(before => name.Match(before) is { Success: true } found
                ? ProductText.Parse(before[found.Index..]) : null)
            .OfType<ProductText>()
            .FirstOrDefault(text => VariantMatcher.Compare(wanted, text) != VariantMatch.Different);
    }

    [GeneratedRegex(@"₹\s?(\d[\d,]*(?:\.\d{1,2})?)")] private static partial Regex Amount();
}
