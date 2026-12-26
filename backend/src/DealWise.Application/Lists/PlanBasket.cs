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
        var found = await reader.PricesAsync(list.Items.Select(i => i.VariantId).ToArray(), now - CompareSavings.Freshness, token);
        // A price without its delivery charge is used only for a product that has no complete price at all.
        var prices = found.GroupBy(p => p.VariantId)
            .SelectMany(item => item.Any(p => p.IsComplete) ? item.Where(p => p.IsComplete) : item)
            .GroupBy(p => (p.VariantId, p.MerchantId))
            .Select(g => g.MinBy(p => (p.KnownTotal, p.Price))!).ToLookup(p => p.VariantId);
        var unpriced = list.Items.Where(i => !prices[i.VariantId].Any()).ToArray();
        var priced = list.Items.Except(unpriced).ToDictionary(i => i.VariantId);
        if (priced.Count == 0) return new BasketView(null, null, true, false, [], unpriced);

        var view = ShopperView.From(await wallets.ReadAsync(owner, token));
        var book = await reader.OffersAsync(found.Select(p => p.MerchantId).ToHashSet(), now, token);
        var items = priced.Values.Select(i => new BasketItem(i.VariantId, prices[i.VariantId].First().ProductId, i.Quantity,
            prices[i.VariantId].Select(p => new ItemPrice(p.MerchantId, p.Price, p.Delivery ?? 0)).ToArray(),
            prices[i.VariantId].Select(p => p.Kind).FirstOrDefault(k => k is not null))).ToArray();
        var solver = new BasketOptimizer(new SavingsCalculator(book, view.Shopper, now), view.Shopper, items, list.Budget);
        var best = solver.Solve(token);
        var names = found.DistinctBy(p => p.MerchantId).ToDictionary(p => p.MerchantId, p => p.Merchant);
        return new BasketView(Total(best, names, prices), solver.SolveOneStore() is { } one ? Total(one, names, prices) : null, best.IsExact,
            best.Plan.Orders.Sum(o => o.Plan.Later) > best.Plan.Later,
            best.Plan.Orders.Select(o => Describe(o, priced, prices, view)).ToArray(), unpriced);
    }

    private static PlanTotal Total(BasketResult result, Dictionary<long, string> names,
        ILookup<Guid, CurrentPrice> prices) => new(
        result.Plan.Orders.Select(o => names[o.MerchantId]).ToArray(), result.Plan.Payable, result.Plan.Later,
        result.Plan.Effective, result.WithinBudget,
        result.Plan.Orders.SelectMany(o => o.Items).All(item => prices[item.Id].All(p => p.IsComplete)));

    private static PlannedOrder Describe(StoreOrder order, Dictionary<Guid, ListItem> items,
        ILookup<Guid, CurrentPrice> prices, ShopperView view)
    {
        var lines = order.Items.Select(line => (line.Quantity, item: items[line.Id],
            price: prices[line.Id].Single(p => p.MerchantId == order.MerchantId))).ToArray();
        return new PlannedOrder(lines[0].price.Merchant,
            lines.Select(l => new PlannedItem(l.item.Product, l.item.Variant, l.Quantity, l.price.Price, l.price.Url)).ToArray(),
            order.Order.Goods, order.Order.Delivery, order.Plan.Payable, order.Plan.Effective,
            view.CardFor(order.Plan), PlanSteps.Describe(order.Plan), view.MembershipsFor(order.MerchantId, order.Plan),
            lines.All(l => l.price.IsComplete), PlanSteps.UnvaluedPoints(order.Plan));
    }
}
