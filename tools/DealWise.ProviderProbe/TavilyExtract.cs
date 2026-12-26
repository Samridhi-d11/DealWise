using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DealWise.ProviderProbe;

internal static class TavilyExtract
{
    private const int MaximumLines = 35, LongestLine = 500;

    internal static readonly string[] Pages =
    [
        "https://www.croma.com/samsung-galaxy-s25-5g-12gb-ram-256gb-mint-/p/313343",
        "https://www.reliancedigital.in/product/samsung-galaxy-s25-5g-256-gb-12-gb-ram-mint-mobile-phone-m6rjuy-8878144",
        "https://www.samsung.com/in/smartphones/galaxy-s/galaxy-s25-mint-256gb-sm-s931blgcins/"
    ];

    public static async Task<string> RunAsync(HttpClient client, string key)
    {
        using var data = await FetchAsync(client, key, Pages);
        return Report(data.RootElement);
    }

    internal static async Task<JsonDocument> FetchAsync(HttpClient client, string key, string[] urls)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.tavily.com/extract");
        request.Headers.Authorization = new("Bearer", key);
        request.Content = JsonContent.Create(new { urls, extract_depth = "basic", format = "text" });
        using var response = await client.SendAsync(request);
        if (!response.IsSuccessStatusCode)
            throw new ProbeException($"Tavily returned HTTP {(int)response.StatusCode}.");

        return JsonDocument.Parse(await response.Content.ReadAsStringAsync());
    }

    internal static string Report(JsonElement root)
    {
        var output = new StringBuilder(
            $"Observed {DateTimeOffset.UtcNow:O} | Unverified page excerpts for manual review");
        foreach (var url in Pages)
        {
            output.AppendLine().AppendLine(url);
            if (Find(root, "failed_results", url).ValueKind == JsonValueKind.Object)
            {
                output.AppendLine("Extraction failed.");
                continue;
            }

            var result = Find(root, "results", url);
            if (result.ValueKind != JsonValueKind.Object || !result.TryGetProperty("raw_content", out var content))
            {
                output.AppendLine("No matching page returned.");
                continue;
            }

            var lines = (content.GetString() ?? "").Split('\n')
                .Select(line => Regex.Replace(line, @"[\p{C}\s]+", " ").Trim())
                .Where(line => Regex.IsMatch(line, @"₹|\bINR\b|\bRs\.|S25|Mint|256\s*GB|stock|MRP|\d{2},\d{3}",
                    RegexOptions.IgnoreCase))
                .Distinct().Take(MaximumLines).ToArray();
            if (lines.Length == 0) output.AppendLine("No price or variant evidence found.");
            foreach (var line in lines) output.AppendLine(line[..Math.Min(LongestLine, line.Length)]);
        }
        return output.ToString();
    }

    internal static JsonElement Find(JsonElement root, string field, string url) =>
        root.TryGetProperty(field, out var rows) && rows.ValueKind == JsonValueKind.Array
            ? rows.EnumerateArray().FirstOrDefault(row => row.GetProperty("url").GetString() == url)
            : default;
}
