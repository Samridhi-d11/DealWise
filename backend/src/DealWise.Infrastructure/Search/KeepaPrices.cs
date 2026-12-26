using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DealWise.Infrastructure.Search;

// Real earlier Amazon prices from Keepa (paid). Failure only leaves the history shorter.
public sealed class KeepaPrices(
    HttpClient client, IOptionsMonitor<ProviderOptions> options, ILogger<KeepaPrices> logger)
{
    public const string Name = "KEEPA";
    private const int India = 10, AmazonSeries = 0, NewSeries = 1;
    private static readonly DateTime Epoch = new(2011, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    // Each entry is the price from that moment until the next one. Null means no offer.
    public async Task<(DateTime At, decimal? Price)[]> ReadAsync(string asin, CancellationToken token)
    {
        var address = $"product?key={Uri.EscapeDataString(options.Get(Name).ApiKey)}&domain={India}"
            + $"&asin={Uri.EscapeDataString(asin)}&history=1";
        try
        {
            using var response = await client.GetAsync(address, token);
            response.EnsureSuccessStatusCode();
            await using var body = await response.Content.ReadAsStreamAsync(token);
            using var document = await JsonDocument.ParseAsync(body, default, token);
            return Read(document.RootElement, asin);
        }
        catch (Exception error) when (ProviderFailure.IsExpected(error, token)) { return Failed(error); }
    }

    private (DateTime, decimal?)[] Failed(Exception error)
    {
        logger.LogWarning("Price history lookup failed: {Provider} {Reason}", Name, error.GetType().Name);
        return [];
    }

    // Amazon's own price where it sells the item, otherwise the lowest new price on Amazon.
    private static (DateTime, decimal?)[] Read(JsonElement root, string asin)
    {
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("products", out var products)
            || products.ValueKind != JsonValueKind.Array) return [];
        var product = products.EnumerateArray().FirstOrDefault(p => p.ValueKind == JsonValueKind.Object
            && p.TryGetProperty("asin", out var id) && id.ValueKind == JsonValueKind.String && id.GetString() == asin);
        if (product.ValueKind != JsonValueKind.Object || !product.TryGetProperty("csv", out var csv)
            || csv.ValueKind != JsonValueKind.Array) return [];
        var amazon = Series(csv, AmazonSeries);
        return amazon.Any(p => p.Item2 is not null) ? amazon : Series(csv, NewSeries);
    }

    // Pairs of Keepa minutes and paise; -1 means there was no offer.
    private static (DateTime, decimal?)[] Series(JsonElement csv, int index)
    {
        if (csv.GetArrayLength() <= index || csv[index].ValueKind != JsonValueKind.Array) return [];
        var values = csv[index].EnumerateArray()
            .Select(v => v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var number) ? number : -1).ToArray();
        return values.Chunk(2).Where(pair => pair.Length == 2 && pair[0] > 0)
            .Select(pair => (Epoch.AddMinutes(pair[0]), pair[1] > 0 ? pair[1] / 100m : (decimal?)null)).ToArray();
    }
}
