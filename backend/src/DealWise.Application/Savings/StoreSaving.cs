namespace DealWise.Application.Savings;

public sealed record SavingStep(string Kind, string Title, decimal Amount, bool Later, string? CouponCode,
    string? SourceUrl);

// Without a confirmed delivery charge, the amounts to pay leave delivery out.
public sealed record StoreSaving(string Merchant, string Url, decimal Listed, decimal? Delivery, decimal Payable,
    decimal Later, decimal Effective, string? Card, SavingStep[] Steps, decimal? UnvaluedPoints, DateTime ObservedAt,
    StoreMembership[] Memberships);
