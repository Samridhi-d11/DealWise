using System.Globalization;
using System.Text.RegularExpressions;

namespace DealWise.Application.Insights;

// Keeps only claims whose words and amounts appear in the page. The page and the AI answer are both untrusted.
public static partial class PageEvidence
{
    private const int MaximumTopics = 6, MaximumOffers = 6, ShortestQuote = 8, LongestQuote = 300,
        LongestName = 40, LongestTitle = 160, LongestSummary = 400;

    public static PageInsight Check(string page, PageClaims claims)
    {
        var text = Plain(page);
        var topics = (claims.Topics ?? []).Select(t => Topic(text, t)).OfType<ReviewTopic>()
            .DistinctBy(t => t.Name.ToUpperInvariant()).Take(MaximumTopics).ToArray();
        var offers = (claims.Offers ?? []).Select(o => Offer(text, o)).OfType<FoundOffer>()
            .DistinctBy(o => (o.Code, o.Evidence)).Take(MaximumOffers).ToArray();
        // A summary without a single proven topic has nothing behind it.
        var reviews = topics.Length == 0 ? null : new ReviewSummary(Summary(text, claims.Summary), true, topics);
        return new PageInsight(reviews, offers);
    }

    private static ReviewTopic? Topic(string page, ClaimedTopic? claim) =>
        Short(claim?.Name, LongestName) is { } name && Quote(page, claim!.Quote) is { } quote
        && Enum.TryParse<Sentiment>(claim.Sentiment, true, out var sentiment) && Enum.IsDefined(sentiment)
            ? new ReviewTopic(name, sentiment, null, quote) : null;

    private static FoundOffer? Offer(string page, ClaimedOffer? claim)
    {
        if (Quote(page, claim?.Quote) is not { } quote || Short(claim!.Title, LongestTitle) is not { } title
            || !Enum.TryParse<OfferKind>(claim.Kind, true, out var kind) || !Enum.IsDefined(kind)) return null;
        // A number that the quote does not contain could be invented.
        if (!Amounts(title).IsSubsetOf(Amounts(quote)))
            title = quote.Length <= LongestTitle ? quote : quote[..LongestTitle];
        var code = Code().IsMatch(claim.Code ?? string.Empty) && Word(quote, claim.Code!) ? claim.Code : null;
        return new FoundOffer(kind, title, code, Amount(quote, claim.Saving), Amount(quote, claim.MinimumOrder), quote);
    }

    private static string? Summary(string page, string? summary) =>
        Short(summary, LongestSummary) is { } text && Amounts(text).IsSubsetOf(Amounts(page)) ? text : null;

    private static string? Quote(string page, string? quote) =>
        Short(quote, LongestQuote) is { Length: >= ShortestQuote } text
        && page.Contains(text, StringComparison.OrdinalIgnoreCase) ? text : null;

    private static decimal? Amount(string quote, decimal? value) =>
        value is > 0 && Amounts(quote).Contains(value.Value) ? value : null;

    private static HashSet<decimal> Amounts(string text) => Number().Matches(text)
        .Select(m => decimal.TryParse(m.Value, NumberStyles.Number, CultureInfo.InvariantCulture, out var value)
            ? value : -1)
        .ToHashSet();

    private static bool Word(string text, string word) => Regex.IsMatch(text, $@"(?<!\w){Regex.Escape(word)}(?!\w)");

    private static string? Short(string? value, int longest) =>
        Plain(value ?? string.Empty) is { Length: > 0 } text && text.Length <= longest ? text : null;

    private static string Plain(string text) => Whitespace().Replace(text, " ").Trim();

    [GeneratedRegex(@"[\p{C}\s]+")] private static partial Regex Whitespace();
    [GeneratedRegex(@"\d[\d,]*(?:\.\d+)?")] private static partial Regex Number();
    [GeneratedRegex(@"^[A-Z0-9]{4,20}$")] private static partial Regex Code();
}
