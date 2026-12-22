using DealWise.Domain.Products;

namespace DealWise.Application.Search;

public sealed class SearchProducts(IProductCatalog catalog, IEnumerable<IProductSource> sources,
    IEnumerable<IPriceDetails> details, TimeProvider clock)
{
    private const int MaximumDetailLookups = 5;

    public bool IsAvailable => sources.Any();

    // Null means the text or link does not name a product.
    public async Task<SearchResult?> ExecuteAsync(string input, CancellationToken token)
    {
        var source = sources.First();
        var stores = await catalog.StoresAsync(token);
        var words = Uri.IsWellFormedUriString(input, UriKind.Absolute) ? StoreLink.Read(input, stores)?.Words : input;
        var wanted = ProductText.Parse(words ?? string.Empty);
        if (!wanted.IsUsable) return null;

        var found = await source.SearchAsync(words!.Trim(), stores, token);
        var observed = clock.GetUtcNow().UtcDateTime;
        var matched = found.Select(listing => new Candidate(listing, Read(listing), wanted))
            .Where(c => c.Match != VariantMatch.Different).ToArray();
        var exact = matched.Where(c => c.Match == VariantMatch.Exact).ToArray();
        var choices = VariantMatcher.Choices(wanted, exact.Select(c => c.Text));
        if (choices.Length > 0)
            return Empty(wanted, source, observed) with { Choices = choices.Select(c => Choice(wanted, c)).ToArray() };

        var priced = await FillPricesAsync(exact, token);
        var attributes = VariantMatcher.Resolve(wanted, exact.Select(c => c.Text));
        var id = priced.Any(p => p.Price is not null)
            ? await catalog.RecordAsync(wanted, attributes, priced, source.Code, observed, token) : (Guid?)null;
        return Compare(Empty(wanted, source, observed) with { Variant = attributes.Label, VariantId = id }, priced,
            matched.Except(exact).Select(c => c.Listing));
    }

    private static SearchResult Empty(ProductText wanted, IProductSource source, DateTime observed) =>
        new(wanted.Name, wanted.Attributes.Label, null, source.IsSample, observed, false, [], []);

    private static VariantChoice Choice(ProductText wanted, VariantAttributes attributes) =>
        new(attributes.Label, $"{wanted.Name} {attributes.Label.Replace(" · ", " ", StringComparison.Ordinal)}");

    // Search titles are often cut short. The store's own address can complete them.
    private static ProductText Read(FoundListing listing) =>
        ProductText.Parse(listing.Title).CompletedBy(ProductText.Parse(listing.Link.Words));

    private async Task<FoundListing[]> FillPricesAsync(Candidate[] exact, CancellationToken token)
    {
        var listings = exact.Select(c => c.Listing).GroupBy(l => l.Link.Url).Select(Merge).ToArray();
        var missing = listings.Where(l => l.Price is null && l.Availability != Availability.OutOfStock)
            .Select(l => l.Link.Url).Take(MaximumDetailLookups).ToArray();
        if (missing.Length == 0 || details.FirstOrDefault() is not { } reader) return listings;
        var prices = await reader.ReadAsync(missing, token);
        return listings.Select(l => l.Price is null && prices.TryGetValue(l.Link.Url, out var price)
            ? l with { Price = price } : l).ToArray();
    }

    // Conflicting quotes for one page cannot be trusted, so the price becomes unknown.
    private static FoundListing Merge(IGrouping<string, FoundListing> page)
    {
        var quotes = page.Where(l => l.Price is not null).DistinctBy(l => l.Price).Take(2).ToArray();
        return quotes.Length == 1 ? quotes[0] : page.First() with { Price = null };
    }

    private static SearchResult Compare(SearchResult result, FoundListing[] exact, IEnumerable<FoundListing> uncertain)
    {
        var ranked = OfferRanking.Rank(exact.Where(l => l.Availability != Availability.OutOfStock),
            l => l.Link.Store.Id, Total);
        var compared = ranked.Select((listing, index) => Offer(listing, true, index + 1));
        var rest = exact.Except(ranked).Select(l => Offer(l, true, null))
            .Concat(uncertain.Select(l => Offer(l, false, null))).OrderByDescending(o => o.ExactVariant)
            .ThenBy(o => o.Availability == nameof(Availability.OutOfStock)).ThenBy(o => o.Price ?? decimal.MaxValue)
            .Take(10);
        return result with { Offers = [.. compared, .. rest], HasWinner = OfferRanking.HasWinner(ranked.Count) };
    }

    private static decimal? Total(FoundListing listing) => listing.Price + listing.DeliveryCharge;

    private static StoreOffer Offer(FoundListing l, bool exact, int? rank) => new(l.Link.Store.Code, l.Link.Store.Name,
        l.Title, l.Link.Url, l.Price, l.DeliveryCharge, Total(l), l.Availability.ToString(), exact, rank,
        l.Rating?.Value, l.Rating?.Count);

    private sealed record Candidate(FoundListing Listing, ProductText Text, ProductText Wanted)
    {
        public VariantMatch Match { get; } = VariantMatcher.Compare(Wanted, Text);
    }
}
