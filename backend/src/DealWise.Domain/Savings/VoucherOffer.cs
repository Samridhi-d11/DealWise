using DealWise.Domain.Shared;

namespace DealWise.Domain.Savings;

// A store gift voucher sold below face value. Face values are multiples of the denomination.
public sealed class VoucherOffer : AuditableEntity
{
    public required long MerchantId { get; init; }
    public required string Code { get; init; }
    public required string Seller { get; init; }
    public required decimal DiscountPercent { get; init; }
    public required decimal Denomination { get; init; }
    public required decimal MaximumFaceValue { get; init; }
    public bool AllowsCoupons { get; init; }
    public required DateTime ValidFrom { get; init; }
    public DateTime? ValidUntil { get; init; }
    public required string SourceUrl { get; init; }
    public DateTime? VerifiedAt { get; init; }

    public bool IsVerifiedOn(DateTime instant) =>
        VerifiedAt is not null && ValidFrom <= instant && (ValidUntil is null || instant < ValidUntil);

    // Never buy more face value than the order can use.
    public decimal FaceValueFor(decimal payable) =>
        decimal.Floor(Math.Min(payable, MaximumFaceValue) / Denomination) * Denomination;

    public decimal SavingOn(decimal faceValue) =>
        Math.Round(faceValue * DiscountPercent / 100, 2, MidpointRounding.ToZero);
}
