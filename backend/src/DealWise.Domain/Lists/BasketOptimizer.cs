using System.Numerics;
using DealWise.Domain.Savings;

namespace DealWise.Domain.Lists;

// Tries every split while that stays small. Larger baskets start from good splits and improve them.
// The work limit keeps a wallet with many cards from holding a request open.
public sealed class BasketOptimizer(SavingsCalculator calculator, Shopper shopper, IReadOnlyList<BasketItem> items,
    decimal? budget, int exactLimit = 20_000)
{
    private const int MaximumWork = 300_000;
    private readonly Dictionary<(long Store, uint Items), StoreOrder[]> _options = [];
    private BasketPlan? _best;
    private int _work;

    public BasketResult Solve(CancellationToken token = default)
    {
        if (items.Count is 0 or > ShoppingList.MaximumItems || items.Any(i => i.Prices.Count == 0))
            throw new ArgumentException("Every item needs a price.", nameof(items));
        (_best, _work) = (null, 0);
        var splits = items.Aggregate(BigInteger.One, (count, item) => count * item.Prices.Count);
        var exact = splits <= exactLimit;
        if (exact) TryAll(new int[items.Count], 0, token);
        if (_work >= MaximumWork) (exact, _work) = (false, 0);
        if (!exact) Improve(token);
        return new BasketResult(_best!, Fits(_best!), exact);
    }

    // Null when no single store sells everything.
    public BasketResult? SolveOneStore()
    {
        (_best, _work) = (null, 0);
        foreach (var split in OneStoreSplits()) Consider(split);
        return _best is null ? null : new BasketResult(_best, Fits(_best), _work < MaximumWork);
    }

    private void TryAll(int[] split, int index, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (index == items.Count)
        {
            Consider(split);
            return;
        }
        for (split[index] = 0; split[index] < items[index].Prices.Count; split[index]++)
            TryAll(split, index + 1, token);
    }

    private void Improve(CancellationToken token)
    {
        var cheapest = items.Select(item =>
            IndexOf(item, item.Prices.MinBy(p => p.UnitPrice * item.Quantity + p.Delivery)!.MerchantId)).ToArray();
        foreach (var start in OneStoreSplits().Append(cheapest).ToArray())
        {
            var split = start;
            Consider(split);
            while (Step(split, token) is { } next) split = next;
        }
    }

    // Moves one item at a time and stops when no move helps.
    private int[]? Step(int[] split, CancellationToken token)
    {
        var before = _best;
        int[]? improved = null;
        for (var i = 0; i < items.Count; i++)
            for (var choice = 0; choice < items[i].Prices.Count; choice++)
            {
                token.ThrowIfCancellationRequested();
                if (choice == split[i]) continue;
                var candidate = (int[])split.Clone();
                candidate[i] = choice;
                Consider(candidate);
                if (ReferenceEquals(before, _best)) continue;
                (before, improved) = (_best, candidate);
            }
        return improved;
    }

    private IEnumerable<int[]> OneStoreSplits() =>
        items[0].Prices.Select(p => p.MerchantId).Where(store => items.All(i => IndexOf(i, store) >= 0))
            .Select(store => items.Select(i => IndexOf(i, store)).ToArray());

    private static int IndexOf(BasketItem item, long store)
    {
        for (var i = 0; i < item.Prices.Count; i++)
            if (item.Prices[i].MerchantId == store) return i;
        return -1;
    }

    // Prices one split. Each store's basket is a bit mask of item positions.
    private void Consider(int[] split)
    {
        var baskets = new Dictionary<long, uint>();
        for (var i = 0; i < split.Length; i++)
        {
            var store = items[i].Prices[split[i]].MerchantId;
            baskets[store] = baskets.GetValueOrDefault(store) | 1u << i;
        }
        var orders = baskets.OrderBy(b => b.Key).Select(b => Options(b.Key, b.Value)).ToArray();
        Combine(orders, new StoreOrder[orders.Length], 0);
    }

    private void Combine(StoreOrder[][] orders, StoreOrder[] chosen, int index)
    {
        if (_best is not null && (++_work >= MaximumWork || CannotImprove(orders, chosen, index))) return;
        if (index < orders.Length)
        {
            foreach (var option in orders[index])
            {
                chosen[index] = option;
                Combine(orders, chosen, index + 1);
            }
            return;
        }
        var plan = new BasketPlan([.. chosen], chosen.Sum(o => o.Plan.Payable),
            RewardLimits.Later(chosen.Select(o => o.Plan), shopper.Programs));
        if (_best is null || IsBetter(plan, _best)) _best = plan;
    }

    // Sharing a reward limit can only raise the cost, so the unshared sums are safe lower bounds.
    private bool CannotImprove(StoreOrder[][] orders, StoreOrder[] chosen, int index)
    {
        var payable = chosen.Take(index).Sum(o => o.Plan.Payable)
            + orders.Skip(index).Sum(plans => plans.Min(o => o.Plan.Payable));
        if (!Fits(_best!)) return payable > _best!.Payable;
        if (payable > budget) return true;
        // Useful puts the lowest effective cost first.
        var effective = chosen.Take(index).Sum(o => o.Plan.Effective)
            + orders.Skip(index).Sum(plans => plans[0].Plan.Effective);
        return effective > _best!.Effective;
    }

    private bool Fits(BasketPlan plan) => budget is null || plan.Payable <= budget;

    // Affordable plans always beat unaffordable ones. When nothing fits, spend the least today.
    private bool IsBetter(BasketPlan plan, BasketPlan current)
    {
        var fits = Fits(plan);
        if (fits != Fits(current)) return fits;
        return Rank(plan, fits).CompareTo(Rank(current, fits)) < 0;
    }

    private static (decimal First, decimal Second, int Stores) Rank(BasketPlan plan, bool fits) =>
        fits ? (plan.Effective, plan.Payable, plan.Orders.Count) : (plan.Payable, plan.Effective, plan.Orders.Count);

    private StoreOrder[] Options(long store, uint mask)
    {
        if (_options.TryGetValue((store, mask), out var known)) return known;
        var chosen = items.Where((_, i) => (mask & 1u << i) != 0).ToArray();
        var prices = chosen.Select(item => item.Prices[IndexOf(item, store)]).ToArray();
        var lines = chosen.Select((item, i) =>
            new OrderLine(item.ProductId, prices[i].UnitPrice * item.Quantity, item.Kind)).ToArray();
        var order = new Order(store, lines, prices.Sum(p => p.Delivery));
        return _options[(store, mask)] = Useful(calculator.Plans(order))
            .Select(plan => new StoreOrder(store, chosen, order, plan)).ToArray();
    }

    // Drops plans that another plan on the same card beats on every measure that matters.
    private static IEnumerable<SavingsPlan> Useful(IEnumerable<SavingsPlan> plans) =>
        plans.GroupBy(p => p.Card?.Id).SelectMany(card =>
        {
            var kept = new List<SavingsPlan>();
            var ordered = card.OrderBy(p => p.Effective).ThenBy(p => p.Payable).ThenBy(Reward).ThenBy(p => p.Steps);
            foreach (var plan in ordered)
                if (!kept.Any(k => k.Payable <= plan.Payable && Reward(k) <= Reward(plan))) kept.Add(plan);
            return kept;
        }).OrderBy(p => p.Effective).ThenBy(p => p.Payable).ThenByDescending(p => p.UnvaluedPoints);

    private static decimal Reward(SavingsPlan plan) => plan.RewardValue?.Value ?? 0;
}
