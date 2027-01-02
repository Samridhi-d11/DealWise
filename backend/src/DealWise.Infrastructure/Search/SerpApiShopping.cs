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
        var address = SerpApiAddress.Search(options.Get(SerpApiSource.Name).ApiKey,
            ("engine", "google_shopping"), ("q", query), ("google_domain", "google.co.in"), ("gl", "in"), ("hl", "en"));
        try
        {
            using var response = await client.GetAsync(address, token);
            response.EnsureSuccessStatusCode();
            await using var body = await response.Content.ReadAsStreamAsync(token);
            using var document = await JsonDocument.ParseAsync(body, default, token);
            return UntrustedJson.Items(document.RootElement, "shopping_results")
                .Select(item => Quote(item, stores)).OfType<StoreQuote>().ToArray();
        }
        catch (Exception error) when (ProviderFailure.IsExpected(error, token)) { return Failed(error); }
    }

    private StoreQuote[] Failed(Exception error)
    {
        logger.LogWarning("Price lookup failed: {Provider} {Reason}", SerpApiSource.Name, error.GetType().Name);
        return [];
    }

    // Only new items sold by an approved store at an explicit one-time rupee price.
    private static StoreQuote? Quote(JsonElement item, IReadOnlyList<Store> stores)
    {
        if (Text(item, "title") is not { Length: <= SerpApiReader.LongestTitle } title
            || Text(item, "source") is not { } source
            || Text(item, "price") is not { } shown || !ShownRupees().IsMatch(shown)
            || item.TryGetProperty("second_hand_condition", out _)
            || UntrustedJson.Rupees(item, "extracted_price") is not { } price) return null;
        var name = Plain(source);
        return stores.FirstOrDefault(s => Plain(s.Name) == name) is { } store
            ? new StoreQuote(store.Id, title, price) : null;
    }

    // Kept exactly as sent, so the price pattern sees what the store showed.
    private static string? Text(JsonElement item, string name) =>
        UntrustedJson.Child(item, name) is { ValueKind: JsonValueKind.String } value ? value.GetString() : null;

    // "Amazon.in" and "Amazon" are one store. "Shopsy By Flipkart" is not Flipkart.
    private static string Plain(string name) =>
        Extra().Replace(name.Trim().ToLowerInvariant(), string.Empty)
            .Replace(" ", string.Empty, StringComparison.Ordinal);

    [GeneratedRegex(@"(?:\.in|\.com|\sindia)$")] private static partial Regex Extra();
    [GeneratedRegex(@"^₹\s?[\d,]+(?:\.\d{1,2})?$")] private static partial Regex ShownRupees();
}
