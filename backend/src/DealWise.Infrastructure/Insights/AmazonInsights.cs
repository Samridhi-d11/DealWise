using System.Text.Json;
using DealWise.Application.Insights;
using DealWise.Infrastructure.Search;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DealWise.Infrastructure.Insights;

// Amazon's own review summary and offers, already structured by SerpApi. One credit per product.
public sealed class AmazonInsights(
    HttpClient client, IOptionsMonitor<ProviderOptions> options, ILogger<AmazonInsights> logger) : IInsightSource
{
    private static readonly Dictionary<string, PageInsight> Nothing = [];

    public bool IsSample => false;

    public bool Reads(ListingPage page) => page.MerchantCode == "AMAZON";

    public async Task<IReadOnlyDictionary<string, PageInsight>> ReadAsync(
        IReadOnlyList<ListingPage> pages, CancellationToken token)
    {
        var page = pages[0];
        var address = $"search.json?engine=amazon_product&amazon_domain=amazon.in&asin={Uri.EscapeDataString(page.ExternalId)}"
            + $"&api_key={Uri.EscapeDataString(options.Get(SerpApiSource.Name).ApiKey)}";
        try
        {
            using var response = await client.GetAsync(address, token);
            response.EnsureSuccessStatusCode();
            await using var body = await response.Content.ReadAsStreamAsync(token);
            using var document = await JsonDocument.ParseAsync(body, default, token);
            return AmazonInsightReader.Read(document.RootElement) is { } insight
                ? new Dictionary<string, PageInsight> { [page.Url] = insight } : Nothing;
        }
        catch (OperationCanceledException error) when (!token.IsCancellationRequested) { return Failed(error); }
        catch (Exception error) when (error is HttpRequestException or JsonException) { return Failed(error); }
    }

    private Dictionary<string, PageInsight> Failed(Exception error)
    {
        logger.LogWarning("Review lookup failed: {Provider} {Reason}", SerpApiSource.Name, error.GetType().Name);
        return Nothing;
    }
}
