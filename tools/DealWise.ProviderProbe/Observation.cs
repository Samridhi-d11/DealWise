using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DealWise.ProviderProbe;

internal sealed record Observation(string Store, string? Url, decimal? Price, string Trace, bool Unavailable = false)
{
    public DateTimeOffset Time { get; init; } = DateTimeOffset.UtcNow;
    public bool NeedsDetail => Url != null && Price == null && !Unavailable;
    private const string Excluded = @"\b(ultra|plus|edge|fe|refurbished|renewed|used|case|cover|bundle"
        + @"|protector|earbuds|128\s*gb|512\s*gb|navy|icyblue|silver|blueblack|pinkgold|coralred)\b|s25\s*\+";
    private const string Stock = @"(?im)^\s*(out of stock|sold out|currently unavailable|get stock alert)\s*$";

    private static bool Target(string value) =>
        Regex.IsMatch(value, @"\bs25\b", RegexOptions.IgnoreCase) &&
        Regex.IsMatch(value, @"\bmint\b", RegexOptions.IgnoreCase) &&
        Regex.IsMatch(value, @"\b256\s*gb\b", RegexOptions.IgnoreCase) &&
        (Regex.IsMatch(value, @"\b12\s*gb\b", RegexOptions.IgnoreCase) ||
         value.Contains("sm-s931blgc", StringComparison.OrdinalIgnoreCase));

    internal static Observation Discover(RetailerScope site, JsonElement root)
    {
        var empty = new Observation(site.Name, null, null, "SerpApi: no exact listing");
        if (!root.TryGetProperty("organic_results", out var items) || items.ValueKind != JsonValueKind.Array)
            return root.TryGetProperty("error", out _) ? empty with { Trace = "SerpApi: error or no results" } : empty;

        var matches = new List<Observation>();
        foreach (var item in items.EnumerateArray())
        {
            if (Deal.ReadOrganic(item) is not { Url: string url } deal || deal.Merchant != site.Name) continue;
            var uri = new Uri(url);
            if (uri.Host != site.Domain && uri.Host != "www." + site.Domain) continue;
            var path = Uri.UnescapeDataString(uri.AbsolutePath).ToLowerInvariant();
            if (!ProductPath(site.Name, path)) continue;
            var identity = deal.Title + " " + path.Replace('-', ' ');
            var snippet = Deal.Field(item, "snippet") ?? "";
            if (Regex.IsMatch(identity, Excluded, RegexOptions.IgnoreCase) ||
                !Regex.IsMatch(identity, @"\bs25\b", RegexOptions.IgnoreCase)) continue;
            if (!Target(identity) && (!Target(identity + " " + snippet) ||
                Regex.IsMatch(snippet, Excluded, RegexOptions.IgnoreCase))) continue;

            var sold = Regex.IsMatch(snippet, @"(?i)\b(out of stock|sold out|currently unavailable)\b");
            matches.Add(new(site.Name, url, sold ? null : deal.Price,
                sold ? "SerpApi: unavailable" : deal.Price == null ? "SerpApi: link" : "SerpApi: INR", sold));
        }
        if (matches.Count == 0) return empty;
        var first = matches.FirstOrDefault(m => m.Price != null)
            ?? matches.FirstOrDefault(m => !m.Unavailable) ?? matches[0];
        return matches.Where(m => m.Price != null).Select(m => m.Price).Distinct().Count() > 1
            ? first with { Price = null, Trace = "SerpApi: conflicting quotes" } : first;
    }

    private static bool ProductPath(string store, string path) => store switch
    {
        "Amazon" => path.Contains("/dp/") || path.Contains("/gp/product/"),
        "Flipkart" or "Croma" => path.Contains("/p/"),
        "Reliance Digital" or "Vijay Sales" => path.Contains("/product/"),
        "Tata CLiQ" => path.Contains("/p-"),
        "Samsung" => path.Contains("/smartphones/") && path.Contains("sm-s931blgc"),
        _ => false
    };

    public Observation Detail(string provider, string text)
    {
        var header = text[..Math.Min(text.Length, 4000)];
        Observation Next(string status, decimal? price = null, bool sold = false) =>
            this with { Trace = Trace + " > " + provider + ": " + status, Price = price,
                Unavailable = sold, Time = DateTimeOffset.UtcNow };
        if (!Target(header) || Regex.IsMatch(header, Excluded, RegexOptions.IgnoreCase))
            return Next(Regex.IsMatch(text, @"^HTTP \d{3}$") ? text : "no confirmed variant");
        if (Regex.IsMatch(header, Stock)) return Next("unavailable", sold: true);

        // Require a standalone selling price followed by MRP. Ignore EMI and promotional text.
        var pattern = Store == "Amazon" && provider == "Playwright"
            ? @"(?im)^[ \t]*₹[ \t]*([\d,]+(?:\.\d{1,2})?)[ \t]*\r?\n\s*M\.R\.P\."
            : @"(?im)^[ \t]*₹[ \t]*([\d,]+(?:\.\d{1,2})?)[ \t]*\r?\n\s*MRP\b";
        var quotes = Regex.Matches(header, pattern);
        if (quotes.Count != 1 || !decimal.TryParse(quotes[0].Groups[1].Value, NumberStyles.Number,
            CultureInfo.InvariantCulture, out var price) || price <= 0) return Next("no clear price");
        return Next("INR", price);
    }
}
