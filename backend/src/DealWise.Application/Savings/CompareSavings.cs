using DealWise.Application.Benefits;
using DealWise.Domain.Products;
using DealWise.Domain.Savings;

namespace DealWise.Application.Savings;

public sealed class CompareSavings(ISavingsReader reader, IWalletReader wallets, TimeProvider clock)
{
    public static readonly TimeSpan Freshness = TimeSpan.FromHours(24);

    public async Task<StoreSaving[]> ExecuteAsync(long owner, Guid variant, CancellationToken token)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var prices = await reader.PricesAsync([variant], now - Freshness, token);
        if (prices.Length == 0) return [];
        var view = ShopperView.From(await wallets.ReadAsync(owner, token));
        var book = await reader.OffersAsync(prices.Select(p => p.MerchantId).ToHashSet(), now, token);
        var calculator = new SavingsCalculator(book, view.Shopper, now);
        return prices.Select(price => (price, plan: calculator.Best(SingleItem(price))))
            .GroupBy(x => x.price.MerchantId)
            .Select(store => store.MinBy(x => (!x.price.IsComplete, x.plan.Effective, x.plan.Payable)))
            // Confirmed totals come first. A price without its delivery charge can't be called lower than them.
            .OrderBy(x => !x.price.IsComplete).ThenBy(x => x.plan.Effective).ThenBy(x => x.plan.Payable)
            .Take(OfferRanking.MaximumStores)
            .Select(x => Describe(x.price, x.plan, view)).ToArray();
    }

    private static Order SingleItem(CurrentPrice price) =>
        new(price.MerchantId, [new OrderLine(price.ProductId, price.Price, price.Kind)], price.Delivery ?? 0);

    private static StoreSaving Describe(CurrentPrice price, SavingsPlan plan, ShopperView view) => new(
        price.Merchant, price.Url, price.Price, price.Delivery, plan.Payable, plan.Later, plan.Effective,
        view.CardFor(plan), PlanSteps.Describe(plan), PlanSteps.UnvaluedPoints(plan), price.ObservedAt,
        view.MembershipsFor(price.MerchantId, plan));
}
