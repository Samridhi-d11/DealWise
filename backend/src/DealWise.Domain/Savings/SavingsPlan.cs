using DealWise.Domain.Benefits;

namespace DealWise.Domain.Savings;

// Amounts are rupees. Later is only the part with a verified value that arrives after paying.
public sealed record SavingsPlan
{
    public Offer? Coupon { get; init; }
    public decimal CouponSaving { get; init; }
    public Offer? BankOffer { get; init; }
    public decimal BankSaving { get; init; }
    public VoucherOffer? Voucher { get; init; }
    public decimal VoucherFaceValue { get; init; }
    public decimal VoucherSaving { get; init; }
    public PaymentCard? Card { get; init; }
    public CardBenefit? Reward { get; init; }
    public BenefitValue? RewardValue { get; init; }
    public decimal Payable { get; init; }
    public decimal Later { get; init; }
    public decimal Effective => Payable - Later;

    // Points without a verified value. They never change an amount and only decide between equal plans.
    public decimal UnvaluedPoints => RewardValue is { Value: null } reward ? reward.Points ?? 0 : 0;

    public int Steps => new object?[] { Coupon, BankOffer, Voucher, Reward }.Count(step => step is not null);
}
