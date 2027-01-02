using DealWise.Application.Benefits;
using DealWise.Application.Lists;
using DealWise.Application.Saved;
using DealWise.Application.Savings;
using DealWise.Domain.Benefits;
using DealWise.Domain.Savings;

namespace DealWise.UnitTests.Savings;

// A store that does not state its delivery charge is still shown, but never beats a complete price.
public sealed class UnknownDeliveryTests
{
    private static readonly Guid Phone = Guid.NewGuid(), Buds = Guid.NewGuid();

    private static readonly CurrentPrice[] Prices =
    [
        Price(Phone, 1, 1000, 40), Price(Phone, 2, 900, null),
        Price(Buds, 1, 500, null), Price(Buds, 2, 450, null)
    ];

    private static CurrentPrice Price(Guid variant, long store, decimal amount, decimal? delivery) =>
        new(variant, variant == Phone ? 10 : 11, store, "Store " + store, "https://example.invalid", amount, delivery,
            DateTime.UtcNow);

    [Fact]
    public async Task Savings_list_complete_prices_first()
    {
        var compare = new CompareSavings(new Reader(), new Wallets(), TimeProvider.System);
        var stores = await compare.ExecuteAsync(1, Phone, default);
        Assert.Equal([("Store 1", 40m, 1040m), ("Store 2", (decimal?)null, 900m)],
            stores.Select(s => (s.Merchant, s.Delivery, s.Effective)));
    }

    [Fact]
    public async Task A_list_uses_them_only_for_products_without_a_complete_price()
    {
        var plan = (await new PlanBasket(new Lists(), new Reader(), new Wallets(), TimeProvider.System)
            .ExecuteAsync(1, Guid.NewGuid(), default))!;
        Assert.Empty(plan.Unpriced);
        Assert.Equal((1490m, false), (plan.Best!.Payable, plan.Best.DeliveryConfirmed));
        Assert.Equal([("Store 1", true), ("Store 2", false)],
            plan.Orders.Select(o => (o.Merchant, o.DeliveryConfirmed)));
    }

    [Theory]
    [InlineData(1489, false)]
    [InlineData(1490, null)]
    [InlineData(5000, null)]
    [InlineData(null, true)]
    public async Task A_budget_is_never_confirmed_without_every_delivery_charge(int? budget, bool? expected)
    {
        var plan = (await new PlanBasket(new Lists(budget), new Reader(), new Wallets(), TimeProvider.System)
            .ExecuteAsync(1, Guid.NewGuid(), default))!;
        Assert.Equal(expected, plan.Best!.WithinBudget);
    }

    [Theory]
    [InlineData(1039, false)]
    [InlineData(1040, true)]
    public async Task A_budget_is_confirmed_when_every_charge_is_known(int budget, bool expected)
    {
        var plan = (await new PlanBasket(new Lists(budget, Phone), new Reader(), new Wallets(), TimeProvider.System)
            .ExecuteAsync(1, Guid.NewGuid(), default))!;
        Assert.Equal(expected, plan.Best!.WithinBudget);
    }

    [Fact]
    public async Task The_wishlist_marks_a_price_before_delivery()
    {
        var entries = await new ReadWishlist(new Wishes(), new Reader(), TimeProvider.System).ExecuteAsync(1, default);
        Assert.Equal([(1040m, "Store 1", true), (450m, "Store 2", false)],
            entries.Select(e => (e.Total!.Value, e.Merchant!, e.DeliveryConfirmed)));
    }

    private sealed class Reader : ISavingsReader
    {
        public Task<CurrentPrice[]> PricesAsync(IReadOnlyCollection<Guid> variants, DateTime since,
            CancellationToken token) =>
            Task.FromResult(Prices.Where(p => variants.Contains(p.VariantId)).ToArray());

        public Task<OfferBook> OffersAsync(IReadOnlyCollection<long> merchants, DateTime instant,
            CancellationToken token) =>
            Task.FromResult(new OfferBook([], [], [], []));
    }

    private sealed class Wallets : IWalletReader
    {
        public Task<Wallet> ReadAsync(long owner, CancellationToken token) =>
            Task.FromResult(new Wallet([], new HashSet<long>(),
            new Dictionary<long, RewardProgram>(), new Dictionary<long, WalletPlan>()));

        public Task<long?> FindMerchantAsync(string code, CancellationToken token) => throw new NotSupportedException();
    }

    private sealed class Wishes : IWishlistStore
    {
        public Task<WishlistProduct[]> ListAsync(long owner, CancellationToken token) =>
            Task.FromResult<WishlistProduct[]>(
            [new(Phone, "Phone", "", DateTime.UtcNow), new(Buds, "Buds", "", DateTime.UtcNow)]);

        public Task<WishlistResult> SaveAsync(long owner, Guid variant, CancellationToken token) =>
            throw new NotSupportedException();
        public Task<bool> RemoveAsync(long owner, Guid variant, CancellationToken token) =>
            throw new NotSupportedException();
    }

    private sealed class Lists(decimal? budget = null, params Guid[] only) : IListStore
    {
        public Task<ListDetails?> ReadAsync(long owner, Guid list, CancellationToken token) =>
            Task.FromResult<ListDetails?>(
            new(list, "Fixture", budget, new ListItem[] { new(Phone, "Phone", "", 1), new(Buds, "Buds", "", 1) }
                .Where(i => only.Length == 0 || only.Contains(i.VariantId)).ToArray()));

        public Task<ListSummary[]> ListAsync(long owner, CancellationToken token) => throw new NotSupportedException();
        public Task<Guid?> CreateAsync(long owner, ListInput input, CancellationToken token) =>
            throw new NotSupportedException();
        public Task<ListResult> UpdateAsync(long owner, Guid list, ListInput input, CancellationToken token) =>
            throw new NotSupportedException();
        public Task<bool> DeleteAsync(long owner, Guid list, CancellationToken token) =>
            throw new NotSupportedException();
        public Task<ListResult> AddItemAsync(long owner, Guid list, ItemInput input, CancellationToken token) =>
            throw new NotSupportedException();
        public Task<ListResult> ChangeItemAsync(long owner, Guid list, Guid variant, int quantity,
            CancellationToken token) => throw new NotSupportedException();
        public Task<bool> RemoveItemAsync(long owner, Guid list, Guid variant, CancellationToken token) =>
            throw new NotSupportedException();
    }
}
