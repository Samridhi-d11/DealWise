using DealWise.Domain.Benefits;
using DealWise.Domain.Cards;
using DealWise.Domain.Lists;
using DealWise.Domain.Savings;

namespace DealWise.UnitTests.Lists;

public sealed class BasketOptimizerTests
{
    private static readonly DateTime Now = new(2026, 6, 15, 0, 0, 0, DateTimeKind.Utc);
    private static readonly Dictionary<long, RewardProgram> NoPrograms = [];

    private static CardBenefit Rate(decimal value, decimal? cap, CapPeriod period = CapPeriod.StatementCycle) => new()
    {
        CardProductId = 1, BenefitCode = "BASE", BenefitValue = value, MaximumBenefit = cap,
        CapPeriod = cap is null ? null : period, ValidFrom = Now, VerifiedAt = Now,
        Calculation = BenefitCalculation.Percentage, SourceUrl = "https://example.invalid"
    };

    private static Offer Coupon(long id, long store, decimal value, decimal minimum)
    {
        var offer = new Offer
        {
            MerchantId = store, Code = "C" + id, Title = "Fixture", Kind = OfferKind.Coupon,
            Calculation = DiscountCalculation.FixedAmount, DiscountValue = value, MinimumOrder = minimum,
            ValidFrom = Now, VerifiedAt = Now, SourceUrl = "https://example.invalid"
        };
        typeof(Domain.Shared.BaseEntity).GetProperty("Id")!.SetValue(offer, id);
        return offer;
    }

    private static PaymentCard Card(CardBenefit benefit) => new(Guid.NewGuid(), 1, 1, CardType.Credit, [benefit]);

    private static BasketItem Item(int quantity, params (long Store, decimal Price, decimal Delivery)[] prices) =>
        new(Guid.NewGuid(), prices.Length, quantity,
            prices.Select(p => new ItemPrice(p.Store, p.Price, p.Delivery)).ToArray());

    private static (BasketOptimizer Solver, SavingsCalculator Calculator) Build(BasketItem[] items,
        decimal? budget = null, Offer[]? offers = null, PaymentCard[]? cards = null, int limit = 20_000)
    {
        var shopper = new Shopper(cards ?? [], new HashSet<long>(), NoPrograms);
        var calculator = new SavingsCalculator(new OfferBook(offers ?? [], [], [], []), shopper, Now);
        return (new BasketOptimizer(calculator, shopper, items, budget, limit), calculator);
    }

    [Fact]
    public void Splits_orders_only_when_delivery_leaves_a_saving()
    {
        BasketItem[] items = [Item(2, (1, 100, 0), (2, 90, 10)), Item(1, (1, 50, 0), (2, 80, 0))];
        var result = Build(items).Solver.Solve();
        Assert.Equal((240m, 2), (result.Plan.Payable, result.Plan.Orders.Count));
        Assert.Equal(250, Build(items).Solver.SolveOneStore()!.Plan.Payable);
        items[0] = Item(2, (1, 100, 0), (2, 90, 25));
        Assert.Equal(250, Build(items).Solver.Solve().Plan.Payable);
    }

    [Fact]
    public void Keeps_items_together_to_reach_a_coupon_threshold()
    {
        BasketItem[] items = [Item(1, (1, 600, 0), (2, 580, 0)), Item(1, (1, 500, 0), (2, 520, 0))];
        var result = Build(items, offers: [Coupon(1, 1, 200, 1100)]).Solver.Solve();
        Assert.Equal((900m, 1), (result.Plan.Payable, result.Plan.Orders.Count));
    }

    [Fact]
    public void Split_orders_share_one_card_limit()
    {
        BasketItem[] items = [Item(1, (1, 1000, 0)), Item(1, (2, 1000, 0))];
        Assert.Equal(60, Build(items, cards: [Card(Rate(5, 60))]).Solver.Solve().Plan.Later);
        Assert.Equal(100, Build(items, cards: [Card(Rate(5, 60, CapPeriod.Transaction))]).Solver.Solve().Plan.Later);
        Assert.Equal(100, Build(items, cards: [Card(Rate(5, 60)), Card(Rate(5, 60))]).Solver.Solve().Plan.Later);
    }

    [Fact]
    public void Budget_limits_todays_payment_not_effective_cost()
    {
        // Store 1 costs 950 after cashback but needs 1000 today. Store 2 costs 960 today.
        BasketItem[] items = [Item(1, (1, 1000, 0), (2, 960, 0))];
        var offers = new[] { Coupon(1, 9, 1, 1) };
        var card = Card(new CardBenefit
        {
            CardProductId = 1, BenefitCode = "STORE", BenefitValue = 5, MerchantId = 1, ValidFrom = Now,
            VerifiedAt = Now, Calculation = BenefitCalculation.Percentage, SourceUrl = "https://example.invalid"
        });
        Assert.Equal(950, Build(items, null, offers, [card]).Solver.Solve().Plan.Effective);
        Assert.Equal(960, Build(items, 999, offers, [card]).Solver.Solve().Plan.Payable);
        var over = Build(items, 900, offers, [card]).Solver.Solve();
        Assert.False(over.WithinBudget);
        Assert.Equal(960, over.Plan.Payable);
    }

    [Fact]
    public void One_store_result_is_missing_when_no_store_has_everything() =>
        Assert.Null(Build([Item(1, (1, 5, 0)), Item(1, (2, 5, 0))]).Solver.SolveOneStore());

    [Fact]
    public void Exact_results_equal_an_independent_exhaustive_search()
    {
        var random = new Random(20261222);
        for (var round = 0; round < 300; round++)
        {
            var (items, offers, cards, budget) = Sample(random);
            var (solver, calculator) = Build(items, budget, offers, cards);
            var result = solver.Solve();
            var expected = Exhaustive(items, calculator, budget);
            Assert.True(result.IsExact);
            Assert.Equal(expected, (result.WithinBudget, result.Plan.Effective, result.Plan.Payable));

            // The large-basket path may miss the best split but must stay honest and feasible.
            var quick = Build(items, budget, offers, cards, limit: 0).Solver.Solve();
            Assert.False(quick.IsExact);
            Assert.Equal(items.Length, quick.Plan.Orders.Sum(o => o.Items.Count));
            if (quick.WithinBudget) Assert.True(quick.Plan.Effective >= expected.Item2);
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData(1)]
    public void A_full_list_finishes_quickly(int? budget)
    {
        var random = new Random(7);
        var items = Enumerable.Range(0, ShoppingList.MaximumItems).Select(_ => Item(1,
            Enumerable.Range(1, 9).Select(s => ((long)s, (decimal)random.Next(100, 5000), (decimal)random.Next(0, 80)))
                .ToArray())).ToArray();
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var cards = Enumerable.Range(1, 8).Select(n => Card(Rate(n, n * 40))).ToArray();
        var result = Build(items, budget, cards: cards).Solver.Solve(limit.Token);
        Assert.False(result.IsExact);
        Assert.Equal(20, result.Plan.Orders.Sum(o => o.Items.Count));
    }

    private static (BasketItem[], Offer[], PaymentCard[], decimal?) Sample(Random random)
    {
        var items = Enumerable.Range(0, random.Next(1, 4)).Select(_ => Item(random.Next(1, 4),
            Enumerable.Range(1, 3).Where(s => s == 1 || random.Next(4) > 0)
                .Select(s => ((long)s, (decimal)random.Next(50, 900), (decimal)random.Next(0, 3) * 20))
                .ToArray())).ToArray();
        var offers = Enumerable.Range(1, 3).Select(s =>
            Coupon(s, s, random.Next(10, 200), random.Next(100, 2000))).ToArray();
        PaymentCard[] cards = [Card(Rate(random.Next(1, 9), random.Next(5, 90))), Card(Rate(random.Next(1, 5), null))];
        return (items, offers, cards[..random.Next(0, 3)], random.Next(3) == 0 ? null : random.Next(200, 4000));
    }

    // Deliberately naive: every split, every checkout, and limits added up from first principles.
    private static (bool, decimal, decimal) Exhaustive(BasketItem[] items, SavingsCalculator calculator,
        decimal? budget)
    {
        IEnumerable<ItemPrice[]> splits = [[]];
        foreach (var item in items) splits = splits.SelectMany(s => item.Prices.Select(p => (ItemPrice[])[.. s, p]));
        var totals = new List<(decimal Effective, decimal Payable)>();
        foreach (var split in splits)
        {
            IEnumerable<SavingsPlan[]> checkouts = [[]];
            foreach (var store in split.Select((p, i) => (p, i)).GroupBy(x => x.p.MerchantId))
            {
                var order = new Order(store.Key, store.Select(x => new OrderLine(items[x.i].ProductId,
                    x.p.UnitPrice * items[x.i].Quantity)).ToArray(), store.Sum(x => x.p.Delivery));
                var plans = calculator.Plans(order).ToArray();
                checkouts = checkouts.SelectMany(c => plans.Select(p => (SavingsPlan[])[.. c, p]));
            }
            totals.AddRange(checkouts.Select(plans =>
            {
                var payable = plans.Sum(p => p.Payable);
                var later = plans.Where(p => p.Reward is not null).GroupBy(p => p.Card!.Id).Sum(card =>
                    Math.Min(card.Sum(p => p.RewardValue!.Value!.Value),
                        card.First().Reward!.MaximumBenefit ?? decimal.MaxValue));
                return (payable - later, payable);
            }));
        }
        var affordable = totals.Where(t => budget is null || t.Payable <= budget).ToArray();
        if (affordable.Length > 0) return (true, affordable.Min().Effective, affordable.Min().Payable);
        var least = totals.OrderBy(t => t.Payable).ThenBy(t => t.Effective).First();
        return (false, least.Effective, least.Payable);
    }
}
