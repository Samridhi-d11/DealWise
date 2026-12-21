using System.Text.Json;

namespace DealWise.ProviderProbe;

internal sealed class Comparison(HttpClient client, Func<string, Task<string>> browse)
{
    public async Task<Observation[]> RunAsync(string serp, string tavily)
    {
        var search = new ShoppingSearch(client, true);
        var rows = await Task.WhenAll(RetailerScope.All.Select(async site =>
        {
            try
            {
                var query = $"site:{site.Domain}{site.PathPrefix} Samsung Galaxy S25 Mint 256GB 12GB";
                using var doc = await search.FetchAsync(serp, query, CancellationToken.None);
                return Observation.Discover(site, doc.RootElement);
            }
            catch (Exception e) when (ProviderError(e))
            {
                return new Observation(site.Name, null, null, "SerpApi: " + (e is ProbeException ? e.Message : "request failed"));
            }
        }));

        // Only reuse previously reviewed product URLs, never old quotes.
        for (var i = 0; i < rows.Length; i++)
        {
            if (rows[i].Url != null) continue;
            var store = rows[i].Store;
            var known = TavilyExtract.Pages.FirstOrDefault(url => RetailerScope.NameFor(new Uri(url)) == store);
            if (known != null) rows[i] = rows[i] with { Url = known, Trace = rows[i].Trace + " > prior link" };
        }
        var urls = rows.Where(r => r.NeedsDetail).Select(r => r.Url!).ToArray();
        if (urls.Length == 0) return rows;
        try
        {
            using var data = await TavilyExtract.FetchAsync(client, tavily, urls);
            for (var i = 0; i < rows.Length; i++)
            {
                var row = rows[i];
                if (!row.NeedsDetail) continue;
                var result = TavilyExtract.Find(data.RootElement, "results", row.Url!);
                var content = result.ValueKind == JsonValueKind.Object &&
                    result.TryGetProperty("raw_content", out var raw) ? raw.GetString() : null;
                rows[i] = row.Detail("Tavily", content ?? "");
            }
        }
        catch (Exception e) when (ProviderError(e))
        {
            rows = rows.Select(r => r.NeedsDetail ? r with { Trace = r.Trace + " > Tavily: failed" } : r).ToArray();
        }

        using var slots = new SemaphoreSlim(1);
        return await Task.WhenAll(rows.Select(async row =>
        {
            if (!row.NeedsDetail) return row;
            await slots.WaitAsync();
            try { return row.Detail("Playwright", await browse(row.Url!)); }
            catch (Exception e) when (e is System.ComponentModel.Win32Exception or IOException or InvalidOperationException)
            {
                return row with { Trace = row.Trace + " > Playwright: failed" };
            }
            finally { slots.Release(); }
        }));
    }

    private static bool ProviderError(Exception e) => e is HttpRequestException or ProbeException
        or OperationCanceledException or JsonException or InvalidOperationException or KeyNotFoundException;

    internal static string Format(Observation[] rows)
    {
        var ranked = rows.Where(r => r.Price > 0 && !r.Unavailable).OrderBy(r => r.Price).ToArray();
        var average = ranked.Length >= 2 ? ranked.Average(r => r.Price) : null;
        var lines = new List<string> { "Galaxy S25 Mint 12GB/256GB | Bengaluru search | PIN delivery, stock and fees unverified" };
        foreach (var row in rows)
        {
            var display = row.Unavailable ? "Unavailable" : row.Price.HasValue ? $"INR {row.Price:F2}" :
                row.NeedsDetail && average.HasValue ? $"Estimate only INR {average:F2} ({ranked.Length} stores)" : "Unknown";
            lines.Add($"{row.Time:O} | {row.Store} | {display} | {row.Trace} | {row.Url}");
        }
        lines.Add(ranked.Length < 2 ? "Insufficient quotes for comparison" :
            "Lowest observed listings: " + string.Join(", ", ranked.Take(3).Select(r => r.Store)));
        return string.Join(Environment.NewLine, lines);
    }
}
