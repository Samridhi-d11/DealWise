using System.Text.Json;
using System.Text.RegularExpressions;
using DealWise.Application.Search;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DealWise.Infrastructure.Search;

// One Google Shopping lookup for prices the search result left out. Failure only leaves them unknown.
public sealed partial class SerpApiShopping(
    HttpClient client, IOptionsMonitor<ProviderOptions> options, ILogger<SerpApiShopping> logger) : IStoreQuotes
{
    public async Task<StoreQuote[]> ReadAsync(string query, IReadOnlyList<Store> stores, CancellationToken token)
    {
        var parameters = new Dictionary<string, string>
        {
            ["engine"] = "google_shopping", ["q"] = query, ["google_domain"] = "google.co.in",
            ["gl"] = "in", ["hl"] = "en", ["api_key"] = options.Get(SerpApiSource.Name).ApiKey
        };
        var address = "search.json?" + string.Join('&',
            parameters.Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value)}"));
        try
        {
            using var response = await client.GetAsync(address, token);
            response.EnsureSuccessStatusCode();
            await using var body = await response.Content.ReadAsStreamAsync(token);
            using var document = await JsonDocument.ParseAsync(body, default, token);
            return document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty("shopping_results", out var items)
                && items.ValueKind == JsonValueKind.Array
                ? items.EnumerateArray().Select(item => Quote(item, stores)).OfType<StoreQuote>().ToArray() : [];
        }
        catch (OperationCanceledException error) when (!token.IsCancellationRequested) { return Failed(error); }
        catch (Exception error) when (error is HttpRequestException or JsonException) { return Failed(error); }
    }

    private StoreQuote[] Failed(Exception error)
    {
        logger.LogWarning("Price lookup failed: {Provider} {Reason}", SerpApiSource.Name, error.GetType().Name);
        return [];
    }

    // Only new items sold by an approved store at an explicit one-time rupee price.
    private static StoreQuote? Quote(JsonElement item, IReadOnlyList<Store> stores)
    {
        if (Text(item, "title") is not { Length: <= 300 } title || Text(item, "source") is not { } source
            || Text(item, "price") is not { } shown || !Rupees().IsMatch(shown)
            || item.TryGetProperty("second_hand_condition", out _)
            || !item.TryGetProperty("extracted_price", out var value) || value.ValueKind != JsonValueKind.Number
            || !value.TryGetDecimal(out var price) || price is <= 0 or >= 100_000_000) return null;
        var name = Plain(source);
        return stores.FirstOrDefault(s => Plain(s.Name) == name) is { } store
            ? new StoreQuote(store.Id, title, decimal.Round(price, 2)) : null;
    }

    private static string? Text(JsonElement item, string name) =>
        item.ValueKind == JsonValueKind.Object && item.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    // "Amazon.in" and "Amazon" are one store. "Shopsy By Flipkart" is not Flipkart.
    private static string Plain(string name) =>
        Extra().Replace(name.Trim().ToLowerInvariant(), string.Empty).Replace(" ", string.Empty, StringComparison.Ordinal);

    [GeneratedRegex(@"(?:\.in|\.com|\sindia)$")] private static partial Regex Extra();
    [GeneratedRegex(@"^₹\s?[\d,]+(?:\.\d{1,2})?$")] private static partial Regex Rupees();
}
