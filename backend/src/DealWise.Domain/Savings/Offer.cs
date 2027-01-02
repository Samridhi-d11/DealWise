using DealWise.Domain.Cards;
using DealWise.Domain.Products;
using DealWise.Domain.Shared;

namespace DealWise.Domain.Savings;

// One dated version of one store promotion. Every restriction must hold before it counts.
public sealed class Offer : AuditableEntity
{
    public required long MerchantId { get; init; }
    public required string Code { get; init; }
    public required string Title { get; init; }
    public required OfferKind Kind { get; init; }
    public string? CouponCode { get; init; }
    public long? BankId { get; init; }
    public CardType? CardType { get; init; }
    public long? CardProductId { get; init; }
    public long? MembershipPlanId { get; init; }
    // Comma separated ProductKind names. Null means the terms do not limit the category.
    public string? EligibleKinds { get; init; }
    public required DiscountCalculation Calculation { get; init; }
    public required decimal DiscountValue { get; init; }
    public decimal? MinimumOrder { get; init; }
    public decimal? MaximumDiscount { get; init; }
    public required DateTime ValidFrom { get; init; }
    public DateTime? ValidUntil { get; init; }
    public required string SourceUrl { get; init; }
    public DateTime? VerifiedAt { get; init; }

    public bool IsVerifiedOn(DateTime instant) =>
        VerifiedAt is not null && ValidFrom <= instant && (ValidUntil is null || instant < ValidUntil);

    // A product whose kind is unclear never qualifies for a category offer.
    public bool Covers(ProductKind? kind) =>
        EligibleKinds is null || (kind is { } known && EligibleKinds.Split(',').Contains(known.ToString()));

    public decimal DiscountOn(decimal amount)
    {
        if (amount <= 0 || amount < MinimumOrder) return 0;
        var discount = Calculation == DiscountCalculation.Percentage ? amount * DiscountValue / 100 : DiscountValue;
        var limited = Math.Min(discount, MaximumDiscount ?? discount);
        return Math.Round(Math.Min(limited, amount), 2, MidpointRounding.ToZero);
    }
}
