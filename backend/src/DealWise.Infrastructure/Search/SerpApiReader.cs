using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using DealWise.Application.Search;
using DealWise.Domain.Products;

namespace DealWise.Infrastructure.Search;

// Treats the response as untrusted. Only approved store pages and explicit rupee prices survive.
internal static partial class SerpApiReader
{
    internal static FoundListing[] Read(JsonElement root, IReadOnlyList<Store> stores)
    {
        if (!root.TryGetProperty("organic_results", out var items) || items.ValueKind != JsonValueKind.Array)
        {
            // Google reports an empty page as an error message.
            if (Text(root, "error")?.Contains("any results", StringComparison.OrdinalIgnoreCase) == true) return [];
            throw new SourceUnavailableException("SerpApi returned no result list.");
        }
        return items.EnumerateArray().Select(item => Listing(item, stores)).OfType<FoundListing>().ToArray();
    }

    private static FoundListing? Listing(JsonElement item, IReadOnlyList<Store> stores)
    {
        if (StoreLink.Read(Text(item, "link"), stores) is not { } link || Text(item, "title") is not { } title)
            return null;
        // Google puts the same store details above or below the snippet text.
        var snippet = Child(item, "rich_snippet");
        JsonElement[] blocks = [Child(snippet, "top"), Child(snippet, "bottom")];
        var details = blocks.Select(block => Child(block, "detected_extensions")).ToArray();
        var notes = blocks.SelectMany(Strings).Append(Text(item, "snippet") ?? string.Empty).ToArray();
        return new FoundListing(link, title.Length <= 300 ? title : title[..300],
            details.Select(Price).FirstOrDefault(price => price is not null), Delivery(notes), Stock(notes),
            details.Select(Rating).FirstOrDefault(rating => rating is not null));
    }

    private static decimal? Price(JsonElement details) =>
        Text(details, "currency") is "₹" or "INR" && details.TryGetProperty("price", out var value)
        && value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out var price)
        && price is > 0 and < 100_000_000 ? decimal.Round(price, 2) : null;

    // A rating without its count is not evidence, so both must be present.
    private static FoundRating? Rating(JsonElement details) =>
        Child(details, "rating") is { ValueKind: JsonValueKind.Number } rating && rating.TryGetDecimal(out var value)
        && Child(details, "reviews") is { ValueKind: JsonValueKind.Number } reviews && reviews.TryGetInt32(out var count)
        && value is >= 0.01m and <= ListingRating.Highest && count > 0
            ? new FoundRating(decimal.Round(value, 2), count) : null;

    private static decimal? Delivery(string[] notes)
    {
        foreach (var note in notes)
        {
            // "Free delivery over ₹499" depends on the basket, so it stays unknown.
            if (FreeDelivery().IsMatch(note)) return 0;
            if (PaidDelivery().Match(note) is { Success: true } paid)
                return decimal.Parse(paid.Groups[1].Value, NumberStyles.Number, CultureInfo.InvariantCulture);
        }
        return null;
    }

    private static Availability Stock(string[] notes)
    {
        if (notes.Any(note => SoldOut().IsMatch(note))) return Availability.OutOfStock;
        return notes.Any(note => InStock().IsMatch(note)) ? Availability.InStock : Availability.Unknown;
    }

    private static IEnumerable<string> Strings(JsonElement top) =>
        Child(top, "extensions") is { ValueKind: JsonValueKind.Array } list
            ? list.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.String).Select(e => e.GetString()!) : [];

    private static JsonElement Child(JsonElement parent, string name) =>
        parent.ValueKind == JsonValueKind.Object && parent.TryGetProperty(name, out var value) ? value : default;

    private static string? Text(JsonElement parent, string name)
    {
        var value = Child(parent, name);
        if (value.ValueKind != JsonValueKind.String) return null;
        var text = Whitespace().Replace(value.GetString()!, " ").Trim();
        return text.Length == 0 ? null : text;
    }

    [GeneratedRegex(@"[\p{C}\s]+")] private static partial Regex Whitespace();
    [GeneratedRegex(@"^\s*free (?:delivery|shipping)\s*$", RegexOptions.IgnoreCase)] private static partial Regex FreeDelivery();
    [GeneratedRegex(@"^\s*(?:₹|INR|Rs\.?)\s?([\d,]{1,7}(?:\.\d{1,2})?) (?:delivery|shipping)\s*$", RegexOptions.IgnoreCase)] private static partial Regex PaidDelivery();
    [GeneratedRegex(@"\b(?:out of stock|sold out|currently unavailable)\b", RegexOptions.IgnoreCase)] private static partial Regex SoldOut();
    [GeneratedRegex(@"^\s*in stock\s*$", RegexOptions.IgnoreCase)] private static partial Regex InStock();
}
