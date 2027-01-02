using System.Diagnostics;
using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;

namespace DealWise.ProviderProbe;

internal sealed class ShoppingSearch(HttpClient client, bool useOrganic = false)
{
    internal static string Query => $"Samsung Galaxy S25 12GB RAM 256GB Mint ({RetailerScope.Sites})";
    internal static string OrganicQuery => $"Samsung Galaxy S25 \"Mint\" \"256 GB\" 12 GB ({RetailerScope.Sites})";
    internal const string Location = "Bengaluru, Karnataka, India";

    public async Task<string> RunAsync(string key, CancellationToken token)
    {
        var started = Stopwatch.GetTimestamp();
        using var data = await FetchAsync(key, useOrganic ? OrganicQuery : Query, token);
        return ShoppingReport.Format(data.RootElement, Stopwatch.GetElapsedTime(started), DateTimeOffset.UtcNow,
            useOrganic);
    }

    internal async Task<JsonDocument> FetchAsync(string key, string query, CancellationToken token)
    {
        var url = QueryHelpers.AddQueryString("https://serpapi.com/search.json",
            new Dictionary<string, string?>
            {
                ["engine"] = useOrganic ? "google" : "google_shopping",
                ["q"] = query,
                ["location"] = Location,
                ["google_domain"] = "google.co.in",
                ["gl"] = "in",
                ["hl"] = "en",
                ["api_key"] = key
            });

        using var response = await client.GetAsync(url, token);
        if (!response.IsSuccessStatusCode)
            throw new ProbeException(DescribeFailure(response.StatusCode));

        return JsonDocument.Parse(await response.Content.ReadAsByteArrayAsync(token));
    }

    private static string DescribeFailure(HttpStatusCode status) => status switch
    {
        HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden => "SerpApi denied access. Check your key and account.",
        HttpStatusCode.TooManyRequests => "SerpApi quota or rate limit reached. No retry made.",
        HttpStatusCode.BadRequest => "SerpApi rejected the search parameters. Check location and engine.",
        _ => $"SerpApi returned HTTP {(int)status}. No retry made."
    };
}
