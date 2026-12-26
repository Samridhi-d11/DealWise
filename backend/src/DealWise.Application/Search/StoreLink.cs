using System.Text.RegularExpressions;

namespace DealWise.Application.Search;

// A merchant product page without query strings, fragments or credentials. Never fetched by the API itself.
public sealed partial record StoreLink(Store Store, string Url, string ExternalId, string Words)
{
    // The lengths of the saved columns.
    private const int LongestId = 400, LongestUrl = 2048;

    public static StoreLink? Read(string? value, IEnumerable<Store> stores)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var url) || !IsPublicPage(url)) return null;
        var store = stores.FirstOrDefault(s => s.Owns(url));
        if (store is null || !IsProduct(store.Code, url.AbsolutePath)) return null;

        var amazon = AmazonItem().Match(url.AbsolutePath);
        var id = amazon.Success ? amazon.Groups[1].Value.ToUpperInvariant() : url.AbsolutePath.TrimEnd('/');
        var link = url.GetLeftPart(UriPartial.Path);
        if (id.Length > LongestId || link.Length > LongestUrl) return null;
        return new StoreLink(store, link, id, Slug(url.AbsolutePath, amazon));
    }

    private static bool IsPublicPage(Uri url) => url.Scheme == Uri.UriSchemeHttps && url.UserInfo.Length == 0
        && url.IsDefaultPort && url.HostNameType == UriHostNameType.Dns;

    private static bool IsProduct(string store, string path) => store switch
    {
        "AMAZON" => AmazonItem().IsMatch(path),
        "FLIPKART" or "CROMA" or "NYKAA" => path.Contains("/p/", StringComparison.OrdinalIgnoreCase),
        "TATA_CLIQ" => path.Contains("/p-", StringComparison.OrdinalIgnoreCase),
        "RELIANCE_DIGITAL" or "VIJAY_SALES" => path.Contains("/product/", StringComparison.OrdinalIgnoreCase)
            || path.Contains("/p/", StringComparison.OrdinalIgnoreCase),
        "MYNTRA" => path.EndsWith("/buy", StringComparison.OrdinalIgnoreCase),
        _ => path.Count(c => c == '/') >= 3
    };

    // The longest hyphenated segment is the product name on every supported store.
    private static string Slug(string path, Match amazon)
    {
        var readable = amazon.Success ? path[..amazon.Index] : path;
        return Uri.UnescapeDataString(readable).Split('/')
            .Where(part => part.Contains('-', StringComparison.Ordinal) && part.Any(char.IsLetter))
            .MaxBy(part => part.Length)?.Replace('-', ' ') ?? string.Empty;
    }

    [GeneratedRegex(@"/(?:dp|gp/product)/([A-Za-z0-9]{10})(?:/|$)")]
    private static partial Regex AmazonItem();
}
