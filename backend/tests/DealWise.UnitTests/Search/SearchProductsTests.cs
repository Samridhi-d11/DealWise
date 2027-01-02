using DealWise.Application.Search;
using DealWise.Domain.Products;

namespace DealWise.UnitTests.Search;

public sealed class SearchProductsTests
{
    private const string Query = "Aster N5 5G Black 8GB 256GB";
    private const string CutShort = "Aster N5 5G (Black, 256 GB Storage, 8 ...";
    private static readonly Store Shop = new(1, "AMAZON", "Amazon", "amazon.in", "/");

    [Fact]
    public async Task A_page_confirms_a_title_that_was_cut_short()
    {
        var pages = new Pages(new StorePage(42000, ["Home", "Aster N5 5G (Black, 256 GB) (8 GB RAM)"], string.Empty));
        var offer = Assert.Single((await SearchAsync(pages, CutShort))!.Offers);
        Assert.Equal((42000m, true, 1), (offer.Price, offer.ExactVariant, offer.Rank));
        Assert.Equal(1, pages.Calls);
    }

    [Theory]
    [InlineData("Aster N5 5G (Black, 256 GB)")]
    [InlineData("Aster N5 Ultra (Black, 256 GB) (8 GB RAM)")]
    [InlineData("Case for Aster N5 Black 8GB 256GB")]
    [InlineData("Aster N5 (8 GB RAM)", "Aster N5 (12 GB RAM)")]
    public async Task An_unclear_page_never_confirms_the_variant(params string[] lines)
    {
        var offer = Assert.Single(
            (await SearchAsync(new Pages(new StorePage(42000, lines, string.Empty)), CutShort))!.Offers);
        Assert.Equal((false, null), (offer.ExactVariant, offer.Rank));
    }

    [Fact]
    public async Task A_page_for_another_variant_is_dropped() =>
        Assert.Empty((await SearchAsync(
            new Pages(new StorePage(42000, ["Aster N5 5G (Black, 256 GB) (12 GB RAM)"], string.Empty)),
            CutShort))!.Offers);

    // A search for the Airdopes 141 once took the price of the 141 ANC.
    [Fact]
    public async Task A_sibling_model_never_gives_its_price()
    {
        var source = new Source(1599, "boAt Airdopes 141 ANC TWS in Ear Earbuds with 32 dB ANC, Gunmetal Black");
        var result = await new SearchProducts(new Catalog(), [source], [], [], TimeProvider.System)
            .ExecuteAsync("boAt Airdopes 141 black", false, default);
        Assert.Empty(result!.Offers);
        Assert.Null(result.VariantId);
    }

    // Black came from an unpriced store, while the priced page sold another colour.
    [Fact]
    public async Task A_colour_from_an_unpriced_store_never_names_the_priced_one()
    {
        var result = await PricedAsync((1199, "Aster N5 Earbuds"), (null, "Aster N5 Earbuds (Black)"));
        Assert.Equal(string.Empty, result.Variant);
        Assert.NotNull(result.VariantId);
        Assert.Equal((1199m, true), (result.Offers[0].Price, result.Offers[0].ExactVariant));
    }

    [Fact]
    public async Task A_priced_store_that_gives_no_colour_is_not_compared_with_one_that_does()
    {
        var result = await PricedAsync((1199, "Aster N5 Earbuds"), (1299, "Aster N5 Earbuds (Black)"));
        Assert.Equal("Black", result.Variant);
        Assert.Equal([(1299m, true), (1199m, false)], result.Offers.Select(o => (o.Price!.Value, o.ExactVariant)));
        Assert.False(result.HasWinner);
    }

    [Fact]
    public async Task A_saved_product_stays_usable_when_no_store_gives_a_price()
    {
        var saved = Guid.NewGuid();
        var result = await new SearchProducts(new Catalog(saved), [new Source(null, "Aster N5 Black")], [], [],
            TimeProvider.System).ExecuteAsync("Aster N5 Black", false, default);
        Assert.Equal(saved, result!.VariantId);
        Assert.Null(Assert.Single(result.Offers).Price);
    }

    [Fact]
    public async Task Complete_listings_and_open_choices_cost_no_page_read()
    {
        var pages = new Pages(null);
        await SearchAsync(pages, "Aster N5 Black 8 GB RAM 256 GB", 42000);
        var result = await new SearchProducts(new Catalog(), [new Source(null, "Aster N5 128 GB", "Aster N5 256 GB")],
            [pages], [], TimeProvider.System).ExecuteAsync("Aster N5", false, default);
        Assert.Equal(2, result!.Choices.Length);
        Assert.Equal(0, pages.Calls);
    }

    [Fact]
    public async Task A_store_is_not_repeated_without_a_price()
    {
        var search = new SearchProducts(new Catalog(), [new Source(null, CutShort, CutShort)], [], [],
            TimeProvider.System);
        Assert.Single((await search.ExecuteAsync(Query, false, default))!.Offers);
    }

    [Theory]
    [InlineData("Aster N5 Mint 256 GB", "Aster N5 5G Mint 256 GB", "Aster N5 4G Mint 256 GB")]
    [InlineData("Dewleaf Serum 30 ml", "Dewleaf Serum 30 ml", "Dewleaf Serum 30 ml Pack of 2")]
    public async Task A_saved_product_opens_without_asking_again(string saved, params string[] titles)
    {
        var search = new SearchProducts(new Catalog(), [new Source(499, titles)], [], [], TimeProvider.System);
        Assert.Equal(2, (await search.ExecuteAsync(saved, false, default))!.Choices.Length);
        var result = (await search.ExecuteAsync(saved, true, default))!;
        Assert.Empty(result.Choices);
        Assert.Equal(titles[0], Assert.Single(result.Offers).Title);
        Assert.DoesNotContain("5G", result.Variant);
        Assert.DoesNotContain("Pack", result.Variant);
    }

    [Theory]
    [InlineData("www.amazon.in/Aster-N5-Black/dp/B0TEST0001?tag=x", true)]
    [InlineData("amazon.in/Aster-N5-Black/dp/B0TEST0001", true)]
    [InlineData("http://www.amazon.in/Aster-N5-Black/dp/B0TEST0001", true)]
    [InlineData("Look at this: https://www.amazon.in/Aster-N5-Black/dp/B0TEST0001?ref=share.", true)]
    [InlineData("Aster N5 https://unknown.example/p/1", false)]
    public async Task A_link_is_read_in_any_form_and_never_sent_to_a_search(string input, bool isSupported)
    {
        var source = new Source(499, "Aster N5 Black");
        var result = await new SearchProducts(new Catalog(), [source], [], [], TimeProvider.System)
            .ExecuteAsync(input, false, default);
        Assert.Equal(isSupported ? "Aster N5" : null, result?.Product);
        Assert.Equal(isSupported ? "Aster N5 Black" : null, source.Asked);
    }

    // "Lipstick" once compared one brand's price as if it were every lipstick.
    [Theory]
    [InlineData("lipstick")]
    [InlineData("red lipstick")]
    [InlineData("matte lipsticks")]
    public async Task A_kind_of_product_asks_which_one_and_costs_no_page_read(string query)
    {
        var pages = new Pages(null);
        var result = await new SearchProducts(new Catalog(), [new Source(499,
            "Buy Aster Velvet Matte Lipstick Online - Red | Amazon.in", "Aster Velvet Matte Lipstick, Pink",
            "Borealis Satin Lip Colour: Long Lasting Lipstick", "Lipstick Online", "Orbit Kajal Black",
            "Case for Lipstick Aster Velvet")],
            [pages], [], TimeProvider.System).ExecuteAsync(query, false, default);
        Assert.Equal(["Aster Velvet Matte Lipstick", "Borealis Satin Lip Colour"],
            result!.Choices.Select(c => c.Query));
        Assert.Empty(result.Offers);
        Assert.Null(result.VariantId);
        Assert.Equal(0, pages.Calls);
    }

    private static async Task<SearchResult> PricedAsync(params (decimal? Price, string Title)[] listings) =>
        (await new SearchProducts(new Catalog(), [new Source(listings)], [], [], TimeProvider.System)
            .ExecuteAsync("Aster N5 Earbuds", false, default))!;

    private static Task<SearchResult?> SearchAsync(Pages pages, string title, decimal? price = null) =>
        new SearchProducts(new Catalog(), [new Source(price, title)], [pages], [], TimeProvider.System)
            .ExecuteAsync(Query, false, default);

    private sealed class Pages(StorePage? page) : IPriceDetails
    {
        public int Calls { get; private set; }

        public Task<IReadOnlyDictionary<string, StorePage>> ReadAsync(
            IReadOnlyList<string> urls, CancellationToken token)
        {
            Calls++;
            return Task.FromResult<IReadOnlyDictionary<string, StorePage>>(
                page is null ? new Dictionary<string, StorePage>() : urls.ToDictionary(url => url, _ => page));
        }
    }

    private sealed class Source(params (decimal? Price, string Title)[] listings) : IProductSource
    {
        public Source(decimal? price, params string[] titles) : this(titles.Select(t => (price, t)).ToArray()) { }

        public string Code => "TEST";
        public bool IsSample => false;
        public string? Asked { get; private set; }

        public Task<FoundListing[]> SearchAsync(string query, IReadOnlyList<Store> stores, CancellationToken token)
        {
            Asked = query;
            return Task.FromResult(listings.Select((listing, i) => new FoundListing(
                StoreLink.Read($"https://www.amazon.in/dp/B0TEST000{i}", stores)!, listing.Title, listing.Price, 0,
                Availability.InStock)).ToArray());
        }
    }

    private sealed class Catalog(Guid? saved = null) : IProductCatalog
    {
        public Task<Store[]> StoresAsync(CancellationToken token) => Task.FromResult<Store[]>([Shop]);

        public Task<Guid?> FindAsync(ProductText product, VariantAttributes attributes, CancellationToken token) =>
            Task.FromResult(saved);

        public Task<Guid> RecordAsync(ProductText product, VariantAttributes attributes, PriceSnapshot snapshot,
            CancellationToken token) => Task.FromResult(Guid.NewGuid());
    }
}
