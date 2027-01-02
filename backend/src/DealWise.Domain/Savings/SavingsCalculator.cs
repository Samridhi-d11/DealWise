using DealWise.Domain.Benefits;

namespace DealWise.Domain.Savings;

// Order of application: coupon, bank discount, delivery, voucher, then rewards on what the card pays.
public sealed class SavingsCalculator(OfferBook book, Shopper shopper, DateTime instant)
{
    // Lowest effective cost first, then the smaller payment today, then the most points, then the simpler checkout.
    public SavingsPlan Best(Order order) =>
        Plans(order).OrderBy(p => p.Effective).ThenBy(p => p.Payable).ThenByDescending(p => p.UnvaluedPoints)
            .ThenBy(p => p.Steps).First();

    public IEnumerable<SavingsPlan> Plans(Order order)
    {
        var offers = book.For(order, instant, shopper.ActivePlans).ToArray();
        Offer?[] coupons = [null, .. offers.Where(o => o.Kind == OfferKind.Coupon)];
        var banks = shopper.Cards.Select(c => c.BankId).ToHashSet();
        VoucherOffer?[] vouchers = [null, .. book.VouchersFor(order, instant).Where(v => v.IsOpenTo(banks))];
        PaymentCard?[] cards = [null, .. shopper.Cards];
        foreach (var coupon in coupons)
            foreach (var card in cards)
            {
                foreach (var voucher in vouchers.Where(v => v is null || coupon is null || v.AllowsCoupons))
                    yield return Build(order, coupon, card, null, voucher);
                // Bank offers need the whole order on the card, so they never join a voucher.
                foreach (var bank in offers.Where(o => Accepts(o, card) && book.Combine(coupon, o)))
                    yield return Build(order, coupon, card, bank, null);
            }
    }

    private static bool Accepts(Offer offer, PaymentCard? card) =>
        offer.Kind != OfferKind.Coupon && card is not null
        && (offer.BankId is null || offer.BankId == card.BankId)
        && (offer.CardType is null || offer.CardType == card.Type)
        && (offer.CardProductId is null || offer.CardProductId == card.CardProductId);

    private SavingsPlan Build(Order order, Offer? coupon, PaymentCard? card, Offer? bank, VoucherOffer? voucher)
    {
        var couponPart = ApplyOffer(coupon, order, 0);
        // Assume the coupon used up the same products, so the bank discount is never overstated.
        var bankPart = ApplyOffer(bank, order, couponPart.Saving);
        var goods = order.Goods - couponPart.Saving - bankPart.Instant;
        var voucherPart = ApplyVoucher(voucher, goods + order.Delivery);
        // Rewards count only goods paid by card at the store. Delivery and voucher purchases are left out.
        var (reward, value) = Reward(order.MerchantId, card, Math.Max(0, goods - voucherPart.FaceValue));
        return new SavingsPlan
        {
            Coupon = couponPart.Used, CouponSaving = couponPart.Saving,
            BankOffer = bankPart.Used, BankSaving = bankPart.Saving,
            Voucher = voucherPart.Used, VoucherSaving = voucherPart.Saving,
            VoucherFaceValue = voucherPart.UsedFaceValue, Card = card, Reward = reward, RewardValue = value,
            Payable = goods + order.Delivery - voucherPart.Saving,
            Later = bankPart.Saving - bankPart.Instant + (value?.Value ?? 0)
        };
    }

    private AppliedOffer ApplyOffer(Offer? offer, Order order, decimal alreadySaved) => offer is null
        ? default : new AppliedOffer(offer, offer.DiscountOn(book.EligibleAmount(offer, order) - alreadySaved));

    private static AppliedVoucher ApplyVoucher(VoucherOffer? voucher, decimal payable)
    {
        if (voucher is null) return default;
        var faceValue = voucher.FaceValueFor(payable);
        return new AppliedVoucher(voucher, faceValue, voucher.SavingOn(faceValue));
    }

    private (CardBenefit?, BenefitValue?) Reward(long merchant, PaymentCard? card, decimal paid)
    {
        if (card is null || paid <= 0) return (null, null);
        var purchase = new Purchase(merchant, paid, SpendChannel.Online, instant, shopper.ActivePlans);
        if (BenefitSelector.Choose(card.Benefits, purchase).Benefit is not { } rate) return (null, null);
        var program = rate.RewardProgramId is { } id ? shopper.Programs.GetValueOrDefault(id) : null;
        return (rate, BenefitValue.Of(rate, program, paid));
    }

    // An offer or voucher that saves nothing is not shown as a step of the plan.
    private readonly record struct AppliedOffer(Offer? Offer, decimal Saving)
    {
        public Offer? Used => Saving > 0 ? Offer : null;
        public decimal Instant => Offer?.Kind == OfferKind.BankInstant ? Saving : 0;
    }

    private readonly record struct AppliedVoucher(VoucherOffer? Voucher, decimal FaceValue, decimal Saving)
    {
        public VoucherOffer? Used => Saving > 0 ? Voucher : null;
        public decimal UsedFaceValue => Saving > 0 ? FaceValue : 0;
    }
}
