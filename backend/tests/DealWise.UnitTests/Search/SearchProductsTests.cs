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
        var offer = Assert.Single((await SearchAsync(new Pages(new StorePage(42000, lines, string.Empty)), CutShort))!.Offers);
        Assert.Equal((false, null), (offer.ExactVariant, offer.Rank));
    }

    [Fact]
    public async Task A_page_for_another_variant_is_dropped() =>
        Assert.Empty((await SearchAsync(new Pages(new StorePage(42000, ["Aster N5 5G (Black, 256 GB) (12 GB RAM)"], string.Empty)), CutShort))!.Offers);

    [Fact]
    public async Task Complete_listings_and_open_choices_cost_no_page_read()
    {
        var pages = new Pages(null);
        await SearchAsync(pages, "Aster N5 Black 8 GB RAM 256 GB", 42000);
        var result = await new SearchProducts(new Catalog(), [new Source(null, "Aster N5 128 GB", "Aster N5 256 GB")], [pages], [],
            TimeProvider.System).ExecuteAsync("Aster N5", default);
        Assert.Equal(2, result!.Choices.Length);
        Assert.Equal(0, pages.Calls);
    }

    [Fact]
    public async Task A_store_is_not_repeated_without_a_price()
    {
        var search = new SearchProducts(new Catalog(), [new Source(null, CutShort, CutShort)], [], [], TimeProvider.System);
        Assert.Single((await search.ExecuteAsync(Query, default))!.Offers);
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
            "Borealis Satin Lip Colour: Long Lasting Lipstick", "Lipstick Online", "Orbit Kajal Black", "Case for Lipstick Aster Velvet")],
            [pages], [], TimeProvider.System).ExecuteAsync(query, default);
        Assert.Equal(["Aster Velvet Matte Lipstick", "Borealis Satin Lip Colour"], result!.Choices.Select(c => c.Query));
        Assert.Empty(result.Offers);
        Assert.Null(result.VariantId);
        Assert.Equal(0, pages.Calls);
    }

    private static Task<SearchResult?> SearchAsync(Pages pages, string title, decimal? price = null) =>
        new SearchProducts(new Catalog(), [new Source(price, title)], [pages], [], TimeProvider.System).ExecuteAsync(Query, default);

    private sealed class Pages(StorePage? page) : IPriceDetails
    {
        public int Calls { get; private set; }

        public Task<IReadOnlyDictionary<string, StorePage>> ReadAsync(IReadOnlyList<string> urls, CancellationToken token)
        {
            Calls++;
            return Task.FromResult<IReadOnlyDictionary<string, StorePage>>(
                page is null ? new Dictionary<string, StorePage>() : urls.ToDictionary(url => url, _ => page));
        }
    }

    private sealed class Source(decimal? price, params string[] titles) : IProductSource
    {
        public string Code => "TEST";
        public bool IsSample => false;

        public Task<FoundListing[]> SearchAsync(string query, IReadOnlyList<Store> stores, CancellationToken token) =>
            Task.FromResult(titles.Select((title, i) => new FoundListing(
                StoreLink.Read($"https://www.amazon.in/dp/B0TEST000{i}", stores)!, title, price, 0, Availability.InStock)).ToArray());
    }

    private sealed class Catalog : IProductCatalog
    {
        public Task<Store[]> StoresAsync(CancellationToken token) => Task.FromResult<Store[]>([Shop]);

        public Task<Guid> RecordAsync(ProductText product, VariantAttributes attributes, PriceSnapshot snapshot,
            CancellationToken token) => Task.FromResult(Guid.NewGuid());
    }
}
