using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using DealWise.Application.Insights;
using DealWise.Application.Search;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DealWise.Infrastructure.Search;

// Reads store pages that the search result left incomplete. Failure only leaves the price unknown.
public sealed partial class TavilyPrices(
    HttpClient client, IOptionsMonitor<ProviderOptions> options, ILogger<TavilyPrices> logger) : IPriceDetails, IPageText
{
    public const string Name = "TAVILY";
    private sealed record Page(string? Url, string? Raw_content);
    private sealed record Reply(Page?[]? Results);

    public async Task<IReadOnlyDictionary<string, StorePage>> ReadAsync(IReadOnlyList<string> urls, CancellationToken token) =>
        (await TextAsync(urls, token)).ToDictionary(p => p.Key, p => Read(p.Value));

    public async Task<IReadOnlyDictionary<string, string>> TextAsync(IReadOnlyList<string> urls, CancellationToken token)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "extract")
            {
                Content = JsonContent.Create(new { urls, extract_depth = "basic", format = "text" })
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", options.Get(Name).ApiKey);
            using var response = await client.SendAsync(request, token);
            response.EnsureSuccessStatusCode();
            var reply = await response.Content.ReadFromJsonAsync<Reply>(token);
            return (reply?.Results ?? []).OfType<Page>().Where(p => p.Url is not null && urls.Contains(p.Url))
                .DistinctBy(p => p.Url).ToDictionary(p => p.Url!, p => p.Raw_content ?? string.Empty);
        }
        catch (OperationCanceledException error) when (!token.IsCancellationRequested) { return Failed(error); }
        catch (Exception error) when (error is HttpRequestException or JsonException or NotSupportedException)
        {
            return Failed(error);
        }
    }

    private Dictionary<string, string> Failed(Exception error)
    {
        logger.LogWarning("Price lookup failed: {Provider} {Reason}", Name, error.GetType().Name);
        return Nothing;
    }

    private static readonly Dictionary<string, string> Nothing = [];

    // A standalone price directly above the MRP. EMI, exchange and promotional amounts never match.
    internal static StorePage Read(string text)
    {
        var start = text[..Math.Min(text.Length, 4000)];
        var matches = SellingPrice().Matches(start);
        var quotes = matches.Select(m => m.Groups[1].Value).Distinct().Take(2).ToArray();
        return quotes.Length == 1 && decimal.TryParse(quotes[0], NumberStyles.Number, CultureInfo.InvariantCulture,
            out var price) && price is > 0 and < 100_000_000
            ? new StorePage(price, start[..matches[0].Index].Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries), start)
            : new StorePage(null, [], start);
    }

    [GeneratedRegex(@"^[ \t]*₹[ \t]*([\d,]+(?:\.\d{1,2})?)[ \t]*\r?\n\s*(?:MRP|M\.R\.P)\b", RegexOptions.IgnoreCase | RegexOptions.Multiline)]
    private static partial Regex SellingPrice();
}
