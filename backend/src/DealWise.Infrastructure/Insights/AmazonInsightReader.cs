using System.Text.Json;
using System.Text.RegularExpressions;
using DealWise.Application.Insights;
using DealWise.Infrastructure.Search;
using static DealWise.Infrastructure.Search.UntrustedJson;

namespace DealWise.Infrastructure.Insights;

// Treats the response as untrusted. Missing or malformed parts are skipped, because every part is optional.
internal static partial class AmazonInsightReader
{
    private const int MaximumTopics = 6, MaximumOffers = 6, MaximumBuyerReviews = 4,
        LongestText = 400, HighestStars = 5;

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
        // Amazon writes a summary only for some products, but most pages show a few reviews.
        var buyerReviews = Items(reviews, "authors_reviews").Select(BuyerReview).OfType<BuyerReview>()
            .DistinctBy(r => r.Text).Take(MaximumBuyerReviews).ToArray();
        return text is null && topics.Length == 0 && buyerReviews.Length == 0
            ? null : new ReviewSummary(text, false, topics, buyerReviews);
    }

    private static BuyerReview? BuyerReview(JsonElement item) =>
        (Text(item, "text") ?? Text(item, "title")) is { } text ? new BuyerReview(Stars(item), text) : null;

    private static int? Stars(JsonElement item) =>
        Child(item, "rating") is { ValueKind: JsonValueKind.Number } rating && rating.TryGetDecimal(out var stars)
        && stars is >= 1 and <= HighestStars ? (int)stars : null;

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
        return new FoundOffer(OfferKind.Bank, text, null, Rupees(item, "extracted_savings"), null, text);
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
        return new FoundOffer(kind, text, code, Rupees(item, "discount"), Rupees(item, "minimum_purchase"), text);
    }

    private static string? Text(JsonElement parent, string name)
    {
        var text = UntrustedJson.Text(parent, name);
        return text is { Length: > LongestText } ? text[..(LongestText - 1)] + "…" : text;
    }

    [GeneratedRegex(@"^[A-Za-z0-9]{3,20}$")] private static partial Regex Code();
}
