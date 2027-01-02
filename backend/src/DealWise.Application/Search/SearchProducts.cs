using DealWise.Domain.Products;

namespace DealWise.Application.Search;

public sealed class SearchProducts(IProductCatalog catalog, IEnumerable<IProductSource> sources,
    IEnumerable<IPriceDetails> details, IEnumerable<IStoreQuotes> quotes, TimeProvider clock)
{
    private const int MaximumDetailLookups = 5, MaximumUnrankedOffers = 10;

    public bool IsAvailable => sources.Any();

    // Null means the text or link does not name a product. A saved product is searched for as it was saved,
    // so it means one item and the usual network unless its name says otherwise.
    public async Task<SearchResult?> ExecuteAsync(string input, bool isSaved, CancellationToken token)
    {
        var source = sources.First();
        var stores = await catalog.StoresAsync(token);
        var words = WebLink.Find(input) is { } link ? StoreLink.Read(link, stores)?.Words : input;
        var wanted = ProductText.Parse(words ?? string.Empty);
        if (!wanted.IsUsable) return null;
        if (isSaved) wanted = wanted.WithAttributes(wanted.Attributes.WithUsual());

        var found = await source.SearchAsync(words!.Trim(), stores, token);
        var observed = clock.GetUtcNow().UtcDateTime;
        if (BroadSearch.Choices(wanted, found.Select(listing => listing.Title), stores) is { Length: > 0 } products)
            return Empty(wanted, source, observed) with { Choices = products };
        var matched = Matching(found.Select(listing => new Candidate(listing, Read(listing), wanted)))
            .GroupBy(c => c.Listing.Link.Url).Select(Merge).ToArray();
        // A choice is asked for before the extra lookups, because those cost credits.
        if (Choices(wanted, matched).Length == 0)
            matched = Matching(await CompleteAsync(matched, wanted, words!.Trim(), stores, token));
        if (Choices(wanted, matched) is { Length: > 0 } choices)
            return Empty(wanted, source, observed) with { Choices = choices.Select(c => Choice(wanted, c)).ToArray() };

        var attributes = Named(wanted, Exact(matched));
        var exact = Stating(attributes, wanted, Exact(matched));
        var listings = exact.Select(c => c.Listing).ToArray();
        var id = listings.Any(l => l.Price is not null)
            ? await catalog.RecordAsync(wanted, attributes, new(listings, source.Code, observed), token)
            : await catalog.FindAsync(wanted, attributes, token);
        return Compare(Empty(wanted, source, observed) with { Variant = attributes.Label, VariantId = id }, listings,
            matched.Except(exact).Select(c => c.Listing));
    }

    // The priced listings name the variant, so a price is never shown under a colour that only an unpriced one gave.
    private static VariantAttributes Named(ProductText wanted, Candidate[] exact)
    {
        var priced = exact.Where(c => c.Listing.Price is not null).ToArray();
        return VariantMatcher.Resolve(wanted, (priced.Length > 0 ? priced : exact).Select(c => c.Text));
    }

    // A listing that doesn't give the named colour, size or storage may be another variant, so it is not compared.
    private static Candidate[] Stating(VariantAttributes attributes, ProductText wanted, Candidate[] exact)
    {
        var variant = wanted.WithAttributes(attributes);
        return exact.Where(c => VariantMatcher.Compare(variant, c.Text) == VariantMatch.Exact).ToArray();
    }

    private static SearchResult Empty(ProductText wanted, IProductSource source, DateTime observed) =>
        new(wanted.Name, wanted.Attributes.WithoutUsual().Label, null, source.IsSample, observed, false, [], []);

    private static VariantChoice Choice(ProductText wanted, VariantAttributes attributes) =>
        new(attributes.Label, $"{wanted.Name} {attributes.Label.Replace(" · ", " ", StringComparison.Ordinal)}");

    // Search titles are often cut short. The store's own address can complete them.
    private static ProductText Read(FoundListing listing) =>
        ProductText.Parse(listing.Title).CompletedBy(ProductText.Parse(listing.Link.Words));

    private static Candidate[] Matching(IEnumerable<Candidate> candidates) =>
        candidates.Where(c => c.Match != VariantMatch.Different).ToArray();

    private static Candidate[] Exact(Candidate[] matched) =>
        matched.Where(c => c.Match == VariantMatch.Exact).ToArray();

    private static VariantAttributes[] Choices(ProductText wanted, Candidate[] matched) =>
        VariantMatcher.Choices(wanted, Exact(matched).Select(c => c.Text));

    // One batch each. Pages of confirmed variants come first, then those whose title was too short to tell.
    private async Task<Candidate[]> CompleteAsync(Candidate[] matched, ProductText wanted, string query,
        Store[] stores, CancellationToken token)
    {
        var unclear = matched.Where(c => c.Listing.Availability != Availability.OutOfStock
                && (c.Listing.Price is null || c.Match == VariantMatch.Uncertain))
            .OrderByDescending(c => c.Match).Select(c => c.Listing.Link.Url).Take(MaximumDetailLookups).ToArray();
        if (unclear.Length == 0) return matched;
        var reading = details.FirstOrDefault()?.ReadAsync(unclear, token);
        var quoting = quotes.FirstOrDefault()?.ReadAsync(query, stores, token);
        var pages = reading is null ? new Dictionary<string, StorePage>() : await reading;
        var offers = quoting is null ? [] : await quoting;
        return matched.Select(c => unclear.Contains(c.Listing.Link.Url)
            ? Complete(c, pages.GetValueOrDefault(c.Listing.Link.Url), offers) : c).ToArray();
    }

    private static Candidate Complete(Candidate candidate, StorePage? page, StoreQuote[] offers)
    {
        var (listing, text, wanted) = candidate;
        if (page?.Price is { } price)
            return new Candidate(listing with { Price = listing.Price ?? price },
                VariantMatcher.Confirm(wanted, text, page.Lines), wanted);
        if (listing.Price is not null) return candidate;
        var ownOffers = offers.Where(o => o.StoreId == listing.Link.Store.Id);
        return QuoteEvidence.Find(wanted, text, ownOffers, page?.Text) is { } proof
            ? new Candidate(listing with { Price = proof.Price }, proof.Text, wanted) : candidate;
    }

    // One page can appear twice. Its clearest title counts, and conflicting quotes make the price unknown.
    private static Candidate Merge(IGrouping<string, Candidate> page)
    {
        var clearest = page.MaxBy(c => c.Match)!;
        var quotes = page.Where(c => c.Listing.Price is not null).DistinctBy(c => c.Listing.Price).Take(2).ToArray();
        var listing = quotes.Length == 1 ? quotes[0].Listing : clearest.Listing with { Price = null };
        return clearest with { Listing = listing };
    }

    private static SearchResult Compare(SearchResult result, FoundListing[] exact, IEnumerable<FoundListing> uncertain)
    {
        var ranked = OfferRanking.Rank(exact.Where(l => l.Availability != Availability.OutOfStock),
            l => l.Link.Store.Id, Total);
        var compared = ranked.Select((listing, index) => Offer(listing, true, index + 1));
        // A second unpriced page from one store only repeats it.
        var listed = ranked.Select(l => l.Link.Store.Id).ToHashSet();
        var others = exact.Except(ranked).Select(l => (Listing: l, Exact: true))
            .Concat(uncertain.Select(l => (Listing: l, Exact: false)))
            .OrderByDescending(x => x.Listing.Price is not null).ThenByDescending(x => x.Exact)
            .Where(x => listed.Add(x.Listing.Link.Store.Id) || x.Listing.Price is not null);
        var rest = others.Select(x => Offer(x.Listing, x.Exact, null)).OrderByDescending(o => o.ExactVariant)
            .ThenBy(o => o.Availability == nameof(Availability.OutOfStock)).ThenBy(o => o.Price ?? decimal.MaxValue)
            .Take(MaximumUnrankedOffers);
        return result with { Offers = [.. compared, .. rest], HasWinner = OfferRanking.HasWinner(ranked.Count) };
    }

    private static decimal? Total(FoundListing listing) => listing.Price + listing.DeliveryCharge;

    private static StoreOffer Offer(FoundListing listing, bool exact, int? rank) =>
        new(listing.Link.Store.Code, listing.Link.Store.Name, listing.Title, listing.Link.Url, listing.Price,
            listing.DeliveryCharge, Total(listing), listing.Availability.ToString(), exact, rank,
            listing.Rating?.Value, listing.Rating?.Count, listing.Link.ExternalId);

    private sealed record Candidate(FoundListing Listing, ProductText Text, ProductText Wanted)
    {
        public VariantMatch Match { get; } = VariantMatcher.Compare(Wanted, Text);
    }
}
