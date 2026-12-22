using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using DealWise.Application.Search;
using Microsoft.Extensions.Options;

namespace DealWise.Infrastructure.Search;

// Reads a selling price from store pages when the search result had none. Failure only leaves it unknown.
public sealed partial class TavilyPrices(HttpClient client, IOptionsMonitor<ProviderOptions> options) : IPriceDetails
{
    public const string Name = "TAVILY";
    private sealed record Page(string? Url, string? Raw_content);
    private sealed record Reply(Page?[]? Results);

    public async Task<IReadOnlyDictionary<string, decimal>> ReadAsync(IReadOnlyList<string> urls, CancellationToken token)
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
                .DistinctBy(p => p.Url).Select(p => (Url: p.Url!, Price: Price(p.Raw_content ?? string.Empty)))
                .Where(p => p.Price is not null).ToDictionary(p => p.Url, p => p.Price!.Value);
        }
        catch (OperationCanceledException) when (!token.IsCancellationRequested) { return Nothing; }
        catch (Exception error) when (error is HttpRequestException or JsonException or NotSupportedException)
        {
            return Nothing;
        }
    }

    private static readonly Dictionary<string, decimal> Nothing = [];

    // A standalone price directly above the MRP. EMI, exchange and promotional amounts never match.
    internal static decimal? Price(string text)
    {
        var quotes = SellingPrice().Matches(text[..Math.Min(text.Length, 4000)])
            .Select(m => m.Groups[1].Value).Distinct().Take(2).ToArray();
        return quotes.Length == 1 && decimal.TryParse(quotes[0], NumberStyles.Number, CultureInfo.InvariantCulture,
            out var price) && price is > 0 and < 100_000_000 ? price : null;
    }

    [GeneratedRegex(@"^[ \t]*₹[ \t]*([\d,]+(?:\.\d{1,2})?)[ \t]*\r?\n\s*(?:MRP|M\.R\.P)\b", RegexOptions.IgnoreCase | RegexOptions.Multiline)]
    private static partial Regex SellingPrice();
}
