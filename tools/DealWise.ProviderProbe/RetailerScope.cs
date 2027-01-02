namespace DealWise.ProviderProbe;

// Phase 1.1 is a single Samsung phone search. Only its own brand store is relevant.
internal sealed record RetailerScope(string Name, string Domain, string PathPrefix = "")
{
    private static readonly RetailerScope[] Stores =
    [
        new("Amazon", "amazon.in"),
        new("Flipkart", "flipkart.com"),
        new("Croma", "croma.com"),
        new("Reliance Digital", "reliancedigital.in"),
        new("Vijay Sales", "vijaysales.com"),
        new("Tata CLiQ", "tatacliq.com"),
        new("Samsung", "samsung.com", "/in/")
    ];

    public static IEnumerable<RetailerScope> All => Stores;
    public static string Sites => string.Join(" OR ", Stores.Select(s => $"site:{s.Domain}{s.PathPrefix}"));

    public static bool Accept(Deal deal)
    {
        var store = Stores.FirstOrDefault(s => s.Matches(deal.Merchant));
        return store != null && (deal.Url == null || store.Owns(new Uri(deal.Url)));
    }

    private bool Matches(string source) =>
        Name.Equals(source, StringComparison.OrdinalIgnoreCase) ||
        Domain.Equals(source, StringComparison.OrdinalIgnoreCase) ||
        ("www." + Domain).Equals(source, StringComparison.OrdinalIgnoreCase) ||
        (Name + " India").Equals(source, StringComparison.OrdinalIgnoreCase);

    private bool Owns(Uri url) =>
        (url.IdnHost == Domain || url.IdnHost.EndsWith("." + Domain, StringComparison.Ordinal)) &&
        url.AbsolutePath.StartsWith(PathPrefix, StringComparison.OrdinalIgnoreCase);

    public static bool IsRetailerLink(Uri url) => Stores.Any(s => s.Owns(url));

    public static string? NameFor(Uri url) => Stores.FirstOrDefault(s => s.Owns(url))?.Name;

    public static string? CanonicalName(string source) => Stores.FirstOrDefault(s => s.Matches(source))?.Name;
}
