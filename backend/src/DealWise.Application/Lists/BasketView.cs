using DealWise.Application.Savings;

namespace DealWise.Application.Lists;

public sealed record PlannedItem(string Product, string Variant, int Quantity, decimal UnitPrice, string Url);

// Without DeliveryConfirmed, Delivery and the amounts to pay hold only the charges that are known.
public sealed record PlannedOrder(string Merchant, PlannedItem[] Items, decimal Goods, decimal Delivery,
    decimal Payable, decimal Effective, string? Card, SavingStep[] Steps, StoreMembership[] Memberships,
    bool DeliveryConfirmed, decimal? UnvaluedPoints);

// WithinBudget is null when the known costs fit but a delivery charge is missing, because that charge may not fit.
public sealed record PlanTotal(string[] Merchants, decimal Payable, decimal Later, decimal Effective,
    bool? WithinBudget, bool DeliveryConfirmed);

// Unpriced items have no price from the last 24 hours and are left out of every total.
public sealed record BasketView(PlanTotal? Best, PlanTotal? OneStore, bool IsExact, bool SharedLimit,
    PlannedOrder[] Orders, ListItem[] Unpriced);
