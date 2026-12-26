using System.ComponentModel;
using System.Text.Json;

namespace DealWise.ProviderProbe;

internal sealed class Comparison(HttpClient client, Func<string, Task<string>> browse)
{
    // Each step only fills what the cheaper one before it left open.
    public async Task<Observation[]> RunAsync(string serp, string tavily)
    {
        var rows = AddKnownLinks(await SearchAsync(serp));
        return await AddBrowserTextAsync(await AddPageTextAsync(rows, tavily));
    }

    private Task<Observation[]> SearchAsync(string key)
    {
        var search = new ShoppingSearch(client, true);
        return Task.WhenAll(RetailerScope.All.Select(async site =>
        {
            try
            {
                var query = $"site:{site.Domain}{site.PathPrefix} Samsung Galaxy S25 Mint 256GB 12GB";
                using var data = await search.FetchAsync(key, query, CancellationToken.None);
                return Observation.Discover(site, data.RootElement);
            }
            catch (Exception error) when (IsProviderError(error))
            {
                var reason = error is ProbeException ? error.Message : "request failed";
                return new Observation(site.Name, null, null, "SerpApi: " + reason);
            }
        }));
    }

    // Only reuse previously reviewed product URLs, never old quotes.
    private static Observation[] AddKnownLinks(Observation[] rows) => rows.Select(row =>
    {
        if (row.Url != null) return row;
        var known = TavilyExtract.Pages.FirstOrDefault(url => RetailerScope.NameFor(new Uri(url)) == row.Store);
        return known == null ? row : row with { Url = known, Trace = row.Trace + " > prior link" };
    }).ToArray();

    private async Task<Observation[]> AddPageTextAsync(Observation[] rows, string key)
    {
        var urls = rows.Where(r => r.NeedsDetail).Select(r => r.Url!).ToArray();
        if (urls.Length == 0) return rows;
        try
        {
            using var data = await TavilyExtract.FetchAsync(client, key, urls);
            // Updated one by one, so pages read before a malformed entry keep their result.
            for (var i = 0; i < rows.Length; i++)
            {
                if (!rows[i].NeedsDetail) continue;
                var result = TavilyExtract.Find(data.RootElement, "results", rows[i].Url!);
                var content = result.ValueKind == JsonValueKind.Object &&
                    result.TryGetProperty("raw_content", out var raw) ? raw.GetString() : null;
                rows[i] = rows[i].Detail("Tavily", content ?? "");
            }
            return rows;
        }
        catch (Exception error) when (IsProviderError(error))
        {
            return rows.Select(r => r.NeedsDetail ? r with { Trace = r.Trace + " > Tavily: failed" } : r).ToArray();
        }
    }

    private async Task<Observation[]> AddBrowserTextAsync(Observation[] rows)
    {
        // One browser at a time.
        using var slots = new SemaphoreSlim(1);
        return await Task.WhenAll(rows.Select(async row =>
        {
            if (!row.NeedsDetail) return row;
            await slots.WaitAsync();
            try { return row.Detail("Playwright", await browse(row.Url!)); }
            catch (Exception error) when (error is Win32Exception or IOException or InvalidOperationException)
            {
                return row with { Trace = row.Trace + " > Playwright: failed" };
            }
            finally { slots.Release(); }
        }));
    }

    private static bool IsProviderError(Exception error) => error is HttpRequestException or ProbeException
        or OperationCanceledException or JsonException or InvalidOperationException or KeyNotFoundException;

    internal static string Format(Observation[] rows)
    {
        var ranked = rows.Where(r => r.Price > 0 && !r.Unavailable).OrderBy(r => r.Price).ToArray();
        var average = ranked.Length >= 2 ? ranked.Average(r => r.Price) : null;
        var lines = new List<string>
        {
            "Galaxy S25 Mint 12GB/256GB | Bengaluru search | PIN delivery, stock and fees unverified"
        };
        lines.AddRange(rows.Select(row => $"{row.Time:O} | {row.Store} | {Display(row)} | {row.Trace} | {row.Url}"));
        lines.Add(ranked.Length < 2 ? "Insufficient quotes for comparison" :
            "Lowest observed listings: " + string.Join(", ", ranked.Take(3).Select(r => r.Store)));
        return string.Join(Environment.NewLine, lines);

        string Display(Observation row)
        {
            if (row.Unavailable) return "Unavailable";
            if (row.Price.HasValue) return $"INR {row.Price:F2}";
            return row.NeedsDetail && average.HasValue
                ? $"Estimate only INR {average:F2} ({ranked.Length} stores)" : "Unknown";
        }
    }
}
