using DealWise.Domain.Savings;

namespace DealWise.Domain.Lists;

public sealed record StoreOrder(long MerchantId, IReadOnlyList<BasketItem> Items, Order Order, SavingsPlan Plan);

// Later is less than the sum of the orders when they share one card reward limit.
public sealed record BasketPlan(IReadOnlyList<StoreOrder> Orders, decimal Payable, decimal Later)
{
    public decimal Effective => Payable - Later;
}

public sealed record BasketResult(BasketPlan Plan, bool WithinBudget, bool IsExact);
