using System.Text.Json;
using System.Text.RegularExpressions;
using DealWise.Application.Insights;

namespace DealWise.Infrastructure.Insights;

// Treats the response as untrusted. Missing or malformed parts are skipped, because every part is optional.
internal static partial class AmazonInsightReader
{
    private const int MaximumTopics = 6, MaximumOffers = 6, LongestText = 400;

    // Null means the response has no product, so the page counts as unread.
    internal static PageInsight? Read(JsonElement root)
    {
        var product = Child(root, "product_results");
        if (product.ValueKind != JsonValueKind.Object) return null;
        var offers = Items(product, "bank_offers").Select(BankOffer)
            .Concat(Items(product, "promotions").Select(Promotion)).OfType<FoundOffer>()
            .DistinctBy(o => (o.Title, o.Code)).Take(MaximumOffers).ToArray();
        return new PageInsight(Reviews(Child(root, "reviews_information")), offers);
    }

    private static ReviewSummary? Reviews(JsonElement reviews)
    {
        var summary = Child(reviews, "summary");
        // Amazon's insights sit inside the summary or beside it.
        var topics = Items(summary, "insights").Concat(Items(reviews, "insights")).Select(Topic).OfType<ReviewTopic>()
            .DistinctBy(t => t.Name).Take(MaximumTopics).ToArray();
        var text = Text(summary, "text");
        return text is null && topics.Length == 0 ? null : new ReviewSummary(text, false, topics);
    }

    private static ReviewTopic? Topic(JsonElement item) =>
        Text(item, "title") is { } name && Enum.TryParse<Sentiment>(Text(item, "sentiment"), true, out var sentiment)
        && Enum.IsDefined(sentiment)
            ? new ReviewTopic(name, sentiment, Count(Child(item, "mentions")),
                Items(item, "examples").Select(e => Text(e, "snippet")).FirstOrDefault(s => s is not null)) : null;

    private static int? Count(JsonElement mentions)
    {
        var total = Child(mentions, "total");
        return total.ValueKind == JsonValueKind.Number && total.TryGetInt32(out var count) && count > 0 ? count : null;
    }

    private static FoundOffer? BankOffer(JsonElement item)
    {
        if ((Text(item, "content") ?? Text(item, "title")) is not { } text) return null;
        // "Cashback" and "Bank Offer" are headings, so the detail below them is the title.
        return new FoundOffer(OfferKind.Bank, text, null, Money(item, "extracted_savings"), null, text);
    }

    private static FoundOffer? Promotion(JsonElement item)
    {
        if (Text(item, "text") is not { } text) return null;
        var code = Text(item, "code") is { } value && Code().IsMatch(value) ? value : null;
        var kind = Text(item, "type") switch
        {
            "coupon" or "promo_code" => OfferKind.Coupon,
            "card" => OfferKind.Bank,
            _ => OfferKind.Promotion
        };
        return new FoundOffer(kind, text, code, Money(item, "discount"), Money(item, "minimum_purchase"), text);
    }

    private static decimal? Money(JsonElement item, string name)
    {
        var value = Child(item, name);
        return value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out var amount)
            && amount is > 0 and < 100_000_000 ? decimal.Round(amount, 2) : null;
    }

    private static IEnumerable<JsonElement> Items(JsonElement parent, string name) =>
        Child(parent, name) is { ValueKind: JsonValueKind.Array } list ? list.EnumerateArray() : [];

    private static JsonElement Child(JsonElement parent, string name) =>
        parent.ValueKind == JsonValueKind.Object && parent.TryGetProperty(name, out var value) ? value : default;

    private static string? Text(JsonElement parent, string name)
    {
        var value = Child(parent, name);
        if (value.ValueKind != JsonValueKind.String) return null;
        var text = Whitespace().Replace(value.GetString()!, " ").Trim();
        return text.Length == 0 ? null : text.Length <= LongestText ? text : text[..(LongestText - 1)] + "…";
    }

    [GeneratedRegex(@"[\p{C}\s]+")] private static partial Regex Whitespace();
    [GeneratedRegex(@"^[A-Za-z0-9]{3,20}$")] private static partial Regex Code();
}
