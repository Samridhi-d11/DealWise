namespace DealWise.Application.Savings;

// CheckedOn is null when the seller's rate has not been confirmed. Such a rate never enters an estimate.
public sealed record GiftCardOption(
    string Store, string Seller, decimal DiscountPercent, decimal Denomination, decimal MaximumFaceValue,
    DateTime? CheckedOn, string SourceUrl, string? Bank, decimal? MonthlyLimit);
