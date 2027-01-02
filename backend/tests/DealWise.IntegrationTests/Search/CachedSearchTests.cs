using DealWise.Application.Search;
using DealWise.Domain.Products;
using DealWise.Infrastructure.Insights;
using DealWise.Infrastructure.Search;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Internal;
using Microsoft.Extensions.Logging.Abstractions;

namespace DealWise.IntegrationTests.Search;

public sealed class CachedSearchTests
{
    private const string Query = "Aster N5 Mint 256 GB";
    private readonly Clock _clock = new();
    private readonly Source _source = new();
    private readonly CachedSearch _search;

    public CachedSearchTests()
    {
        var cache = new MemoryCache(new MemoryCacheOptions { Clock = _clock });
        _search = new CachedSearch(new SearchProducts(new Catalog(), [_source], [], [], TimeProvider.System),
            new SuggestSearch([]), new ShownPages(cache), cache, NullLogger<CachedSearch>.Instance);
    }

    private Task<SearchResult?> FindAsync() => _search.ExecuteAsync(Query, false, default);

    [Fact]
    public async Task A_failed_search_shows_the_earlier_answer_with_its_own_time()
    {
        var first = (await FindAsync())!;
        Assert.False(first.IsOutdated);
        (_source.IsDown, _clock.UtcNow) = (true, _clock.UtcNow.AddHours(23));
        var backup = (await FindAsync())!;
        Assert.True(backup.IsOutdated);
        Assert.Equal((first.ObservedAt, 42000m), (backup.ObservedAt, Assert.Single(backup.Offers).Price));
    }

    [Fact]
    public async Task A_recovered_provider_replaces_the_earlier_answer()
    {
        await FindAsync();
        (_source.IsDown, _clock.UtcNow) = (true, _clock.UtcNow.AddHours(1));
        Assert.True((await FindAsync())!.IsOutdated);
        _source.IsDown = false;
        Assert.False((await FindAsync())!.IsOutdated);
        Assert.Equal(3, _source.Calls);
    }

    [Fact]
    public async Task A_failed_search_without_an_earlier_answer_is_an_error()
    {
        _source.IsDown = true;
        await Assert.ThrowsAsync<SourceUnavailableException>(FindAsync);
    }

    [Fact]
    public async Task An_answer_older_than_a_day_is_not_shown()
    {
        await FindAsync();
        (_source.IsDown, _clock.UtcNow) = (true, _clock.UtcNow.AddHours(25));
        await Assert.ThrowsAsync<SourceUnavailableException>(FindAsync);
    }

    private sealed class Clock : ISystemClock
    {
        public DateTimeOffset UtcNow { get; set; } = DateTimeOffset.UtcNow;
    }

    private sealed class Source : IProductSource
    {
        public bool IsDown { get; set; }
        public int Calls { get; private set; }
        public string Code => "TEST";
        public bool IsSample => false;

        public Task<FoundListing[]> SearchAsync(string query, IReadOnlyList<Store> stores, CancellationToken token)
        {
            Calls++;
            if (IsDown) throw new SourceUnavailableException("The provider is down.");
            var link = StoreLink.Read("https://www.amazon.in/dp/B0TEST0001", stores)!;
            return Task.FromResult<FoundListing[]>([new(link, Query, 42000, 0, Availability.InStock, null)]);
        }
    }

    private sealed class Catalog : IProductCatalog
    {
        public Task<Store[]> StoresAsync(CancellationToken token) =>
            Task.FromResult<Store[]>([new(1, "AMAZON", "Amazon", "amazon.in", "/")]);

        public Task<Guid> RecordAsync(ProductText product, VariantAttributes attributes, PriceSnapshot snapshot,
            CancellationToken token) => Task.FromResult(Guid.NewGuid());

        public Task<Guid?> FindAsync(ProductText product, VariantAttributes attributes, CancellationToken token) =>
            Task.FromResult<Guid?>(null);
    }
}
