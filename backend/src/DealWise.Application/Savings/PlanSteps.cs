using System.Globalization;
using DealWise.Domain.Savings;

namespace DealWise.Application.Savings;

internal static class PlanSteps
{
    private static readonly NumberFormatInfo Rupees = new() { NumberGroupSizes = [3, 2] };

    internal static SavingStep[] Describe(SavingsPlan plan)
    {
        var steps = new List<SavingStep>();
        if (plan.Coupon is { } coupon)
            steps.Add(new SavingStep("Coupon", coupon.Title, plan.CouponSaving, false, coupon.CouponCode, coupon.SourceUrl));
        if (plan.BankOffer is { } bank)
            steps.Add(new SavingStep("Bank offer", bank.Title, plan.BankSaving, bank.Kind == OfferKind.BankCashback,
                null, bank.SourceUrl));
        if (plan.Voucher is { } voucher)
            steps.Add(new SavingStep("Gift voucher", string.Create(Rupees,
                $"Buy ₹{plan.VoucherFaceValue:N0} of vouchers from {voucher.Seller}")
                + (voucher.BankId is null ? "" : " with your eligible bank card"), plan.VoucherSaving, false, null, voucher.SourceUrl));
        if (plan is { Reward: { } reward, RewardValue.Value: > 0 })
            steps.Add(new SavingStep("Card reward", string.Create(CultureInfo.InvariantCulture,
                $"{reward.BenefitValue:0.##}% back"), plan.RewardValue.Value.Value, true, null, reward.SourceUrl));
        return [.. steps];
    }

    internal static decimal? UnvaluedPoints(SavingsPlan plan) =>
        plan.RewardValue is { Value: null, Points: > 0 } reward ? reward.Points : null;
}
