using System.Text.Json;
using DealWise.Application.Search;
using Microsoft.Extensions.Options;

namespace DealWise.Infrastructure.Search;

// One site-restricted Google search per request. No retries, so a user action costs at most one credit.
public sealed class SerpApiSource(HttpClient client, IOptionsMonitor<ProviderOptions> options) : IProductSource
{
    public const string Name = "SERPAPI";

    public string Code => Name;
    public bool IsSample => false;

    public async Task<FoundListing[]> SearchAsync(string query, IReadOnlyList<Store> stores, CancellationToken token)
    {
        var sites = string.Join(" OR ", stores.Select(s => $"site:{s.Hostname}{s.PathPrefix.TrimEnd('/')}"));
        var parameters = new Dictionary<string, string>
        {
            ["engine"] = "google", ["q"] = $"{query} ({sites})", ["google_domain"] = "google.co.in",
            ["gl"] = "in", ["hl"] = "en", ["num"] = "20", ["api_key"] = options.Get(Name).ApiKey
        };
        var address = "search.json?" + string.Join('&',
            parameters.Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value)}"));
        try
        {
            using var response = await client.GetAsync(address, token);
            if (!response.IsSuccessStatusCode)
                throw new SourceUnavailableException($"SerpApi returned HTTP {(int)response.StatusCode}.");
            await using var body = await response.Content.ReadAsStreamAsync(token);
            using var document = await JsonDocument.ParseAsync(body, default, token);
            return SerpApiReader.Read(document.RootElement, stores);
        }
        catch (OperationCanceledException) when (!token.IsCancellationRequested)
        {
            throw new SourceUnavailableException("SerpApi timed out.");
        }
        catch (Exception error) when (error is HttpRequestException or JsonException)
        {
            throw new SourceUnavailableException("SerpApi could not be read.");
        }
    }
}
