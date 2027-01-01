using DealWise.Application.Benefits;
using DealWise.Application.Savings;
using DealWise.Domain.Lists;
using DealWise.Domain.Savings;

namespace DealWise.Application.Lists;

public sealed class PlanBasket(IListStore lists, ISavingsReader reader, IWalletReader wallets, TimeProvider clock)
{
    public async Task<BasketView?> ExecuteAsync(long owner, Guid id, CancellationToken token)
    {
        if (await lists.ReadAsync(owner, id, token) is not { } list) return null;
        var now = clock.GetUtcNow().UtcDateTime;
        var variants = list.Items.Select(i => i.VariantId).ToArray();
        var found = await reader.PricesAsync(variants, now - CompareSavings.Freshness, token);
        var prices = OnePerStore(found);
        var unpriced = list.Items.Where(i => !prices[i.VariantId].Any()).ToArray();
        var priced = list.Items.Except(unpriced).ToDictionary(i => i.VariantId);
        if (priced.Count == 0) return new BasketView(null, null, true, false, [], unpriced);

        var view = ShopperView.From(await wallets.ReadAsync(owner, token));
        var book = await reader.OffersAsync(found.Select(p => p.MerchantId).ToHashSet(), now, token);
        var items = priced.Values.Select(i => ToBasketItem(i, prices[i.VariantId].ToArray())).ToArray();
        var calculator = new SavingsCalculator(book, view.Shopper, now);
        var solver = new BasketOptimizer(calculator, view.Shopper, items, list.Budget);
        var best = solver.Solve(token);
        var oneStore = solver.SolveOneStore();
        var names = found.DistinctBy(p => p.MerchantId).ToDictionary(p => p.MerchantId, p => p.Merchant);
        return new BasketView(Total(best), oneStore is null ? null : Total(oneStore),
            best.IsExact, best.Plan.Orders.Sum(o => o.Plan.Later) > best.Plan.Later,
            best.Plan.Orders.Select(o => Describe(o, priced, prices, view)).ToArray(), unpriced);

        PlanTotal Total(BasketResult result) => Summarize(result, names, prices, list.Budget is not null);
    }

    // The cheapest usable price of each product at each store. A price without its delivery charge is used only
    // for a product that has no complete price at all.
    private static ILookup<Guid, CurrentPrice> OnePerStore(CurrentPrice[] found) =>
        found.GroupBy(p => p.VariantId)
            .SelectMany(item => item.Any(p => p.IsComplete) ? item.Where(p => p.IsComplete) : item)
            .GroupBy(p => (p.VariantId, p.MerchantId))
            .Select(g => g.MinBy(p => (p.KnownTotal, p.Price))!).ToLookup(p => p.VariantId);

    private static BasketItem ToBasketItem(ListItem item, CurrentPrice[] prices) =>
        new(item.VariantId, prices[0].ProductId, item.Quantity,
            prices.Select(p => new ItemPrice(p.MerchantId, p.Price, p.Delivery ?? 0)).ToArray(),
            prices.Select(p => p.Kind).FirstOrDefault(kind => kind is not null));

    private static PlanTotal Summarize(BasketResult result, Dictionary<long, string> names,
        ILookup<Guid, CurrentPrice> prices, bool hasBudget)
    {
        var plan = result.Plan;
        var isComplete = plan.Orders.SelectMany(o => o.Items).All(item => prices[item.Id].All(p => p.IsComplete));
        // Known costs that already exceed the budget stay over it, whatever delivery adds.
        bool? withinBudget = hasBudget && result.WithinBudget && !isComplete ? null : result.WithinBudget;
        return new PlanTotal(plan.Orders.Select(o => names[o.MerchantId]).ToArray(), plan.Payable, plan.Later,
            plan.Effective, withinBudget, isComplete);
    }

    private static PlannedOrder Describe(StoreOrder order, Dictionary<Guid, ListItem> items,
        ILookup<Guid, CurrentPrice> prices, ShopperView view)
    {
        var lines = order.Items.Select(line => (line.Quantity, item: items[line.Id],
            price: prices[line.Id].Single(p => p.MerchantId == order.MerchantId))).ToArray();
        var planned = lines.Select(l =>
            new PlannedItem(l.item.Product, l.item.Variant, l.Quantity, l.price.Price, l.price.Url)).ToArray();
        return new PlannedOrder(lines[0].price.Merchant, planned,
            order.Order.Goods, order.Order.Delivery, order.Plan.Payable, order.Plan.Effective,
            view.CardFor(order.Plan), PlanSteps.Describe(order.Plan), view.MembershipsFor(order.MerchantId, order.Plan),
            lines.All(l => l.price.IsComplete), PlanSteps.UnvaluedPoints(order.Plan));
    }
}
