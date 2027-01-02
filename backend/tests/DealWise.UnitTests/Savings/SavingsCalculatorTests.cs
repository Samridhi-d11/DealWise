using DealWise.Domain.Benefits;
using DealWise.Domain.Cards;
using DealWise.Domain.Savings;

namespace DealWise.UnitTests.Savings;

public sealed class SavingsCalculatorTests
{
    private const long Store = 1, Phone = 100, Gold = 101, Bank = 7, OtherBank = 8, Prime = 50;
    private static readonly DateTime Now = new(2026, 6, 15, 0, 0, 0, DateTimeKind.Utc);
    private static readonly HashSet<long> NoPlans = [];
    private long _next;

    private Offer Make(OfferKind kind, decimal value, DiscountCalculation how = DiscountCalculation.Percentage,
        decimal? minimum = null, decimal? cap = null, long? plan = null, bool verified = true, DateTime? until = null)
    {
        var offer = new Offer
        {
            MerchantId = Store, Code = $"{kind}{value}", Title = "Fixture", Kind = kind, Calculation = how,
            DiscountValue = value, MinimumOrder = minimum, MaximumDiscount = cap, MembershipPlanId = plan,
            BankId = kind == OfferKind.Coupon ? null : Bank, ValidFrom = Now.AddDays(-1), ValidUntil = until,
            SourceUrl = "https://example.invalid", VerifiedAt = verified ? Now : null
        };
        typeof(Domain.Shared.BaseEntity).GetProperty("Id")!.SetValue(offer, ++_next);
        return offer;
    }

    private static VoucherOffer Voucher(decimal percent, decimal unit, decimal maximum, bool coupons = false) => new()
    {
        MerchantId = Store, Code = "V", Seller = "Fixture", DiscountPercent = percent, Denomination = unit,
        MaximumFaceValue = maximum, AllowsCoupons = coupons, ValidFrom = Now, VerifiedAt = Now,
        SourceUrl = "https://example.invalid"
    };

    private static PaymentCard Card(decimal rate, long bank = Bank) => new(Guid.NewGuid(), bank, 1, CardType.Credit,
    [
        new CardBenefit
        {
            CardProductId = 1, BenefitCode = "BASE", BenefitValue = rate, ValidFrom = Now, VerifiedAt = Now,
            Calculation = BenefitCalculation.Percentage, SourceUrl = "https://example.invalid"
        }
    ]);

    private static SavingsPlan Best(Offer[] offers, Order order, PaymentCard[]? cards = null, OfferPair[]? pairs = null,
        VoucherOffer[]? vouchers = null, OfferProduct[]? products = null, IReadOnlySet<long>? plans = null) =>
        new SavingsCalculator(new OfferBook(offers, products ?? [], pairs ?? [], vouchers ?? []),
            new Shopper(cards ?? [], plans ?? NoPlans, new Dictionary<long, RewardProgram>()), Now).Best(order);

    private static Order Buy(decimal amount, decimal delivery = 0) =>
        new(Store, [new OrderLine(Phone, amount)], delivery);

    [Theory]
    [InlineData(999.99, 999.99)]
    [InlineData(1000, 900)]
    [InlineData(5000, 4500)]
    [InlineData(8000, 7500)]
    public void Coupon_respects_threshold_and_cap(decimal price, decimal payable) =>
        Assert.Equal(payable, Best([Make(OfferKind.Coupon, 10, minimum: 1000, cap: 500)], Buy(price)).Payable);

    [Fact]
    public void Delivery_is_paid_but_never_discounted()
    {
        var plan = Best([Make(OfferKind.Coupon, 10)], Buy(1000, 50));
        Assert.Equal(950, plan.Payable);
        Assert.Equal(0, plan.Later);
    }

    [Fact]
    public void Compatible_bank_discount_applies_after_the_coupon_and_rewards_apply_last()
    {
        var coupon = Make(OfferKind.Coupon, 10);
        var bank = Make(OfferKind.BankInstant, 10);
        var plan = Best([coupon, bank], Buy(1000, 40), [Card(5)], [new OfferPair(coupon.Id, bank.Id)]);
        // 1000 - 100 = 900, then - 90 = 810, plus 40 delivery. Rewards are 5% of 810.
        Assert.Equal((100m, 90m, 850m, 40.5m, 809.5m),
            (plan.CouponSaving, plan.BankSaving, plan.Payable, plan.Later, plan.Effective));
    }

    [Fact]
    public void Offers_without_verified_stacking_terms_are_alternatives()
    {
        var plan = Best([Make(OfferKind.Coupon, 10), Make(OfferKind.BankInstant, 12)], Buy(1000), [Card(0)]);
        Assert.Null(plan.Coupon);
        Assert.Equal(880, plan.Payable);
    }

    [Fact]
    public void Cashback_lowers_effective_cost_but_not_todays_payment()
    {
        var plan = Best([Make(OfferKind.BankCashback, 10, cap: 75)], Buy(1000), [Card(1)]);
        Assert.Equal((1000m, 85m, 915m), (plan.Payable, plan.Later, plan.Effective));
    }

    [Fact]
    public void Points_without_a_value_decide_between_equal_plans()
    {
        static PaymentCard Points(decimal rate) => new(Guid.NewGuid(), Bank, 1, CardType.Credit,
        [
            new CardBenefit
            {
                CardProductId = 1, BenefitCode = "BASE", BenefitValue = rate, SpendUnit = 100, RewardProgramId = 9,
                ValidFrom = Now, VerifiedAt = Now, Calculation = BenefitCalculation.PointsPerSpendUnit,
                SourceUrl = "https://example.invalid"
            }
        ]);
        var most = Points(4);
        var plan = Best([], Buy(1000), [Points(1), most, Points(2)]);
        Assert.Equal((most, 40m, 1000m), (plan.Card, plan.UnvaluedPoints, plan.Effective));
    }

    [Fact]
    public void Bank_offer_needs_a_card_from_that_bank()
    {
        Offer[] offers = [Make(OfferKind.BankInstant, 10)];
        Assert.Equal(1000, Best(offers, Buy(1000)).Payable);
        Assert.Equal(1000, Best(offers, Buy(1000), [Card(0, OtherBank)]).Payable);
        Assert.Equal(900, Best(offers, Buy(1000), [Card(0)]).Payable);
    }

    [Fact]
    public void Excluded_products_do_not_count_towards_discount_or_threshold()
    {
        var offer = Make(OfferKind.Coupon, 10, minimum: 1000);
        var order = new Order(Store, [new OrderLine(Phone, 900), new OrderLine(Gold, 5000)], 0);
        Assert.Equal(5900, Best([offer], order, products: [new OfferProduct(offer.Id, Gold, true)]).Payable);
        Assert.Equal(5400, Best([offer], order, products: [new OfferProduct(offer.Id, Gold, false)]).Payable);
    }

    [Fact]
    public void Expired_unverified_and_members_only_offers_are_ignored()
    {
        Offer[] offers = [Make(OfferKind.Coupon, 50, until: Now), Make(OfferKind.Coupon, 40, verified: false),
            Make(OfferKind.Coupon, 5, plan: Prime)];
        Assert.Equal(1000, Best(offers, Buy(1000)).Payable);
        Assert.Equal(950, Best(offers, Buy(1000), plans: new HashSet<long> { Prime }).Payable);
    }

    [Fact]
    public void Voucher_covers_whole_denominations_and_leaves_a_residual_payment()
    {
        var plan = Best([], Buy(1250, 30), [Card(2)], vouchers: [Voucher(5, 500, 10000)]);
        // Face value 1000 costs 950. The remaining 280 is paid by card, of which 250 is goods.
        Assert.Equal((1000m, 50m, 1230m, 5m), (plan.VoucherFaceValue, plan.VoucherSaving, plan.Payable, plan.Later));
    }

    [Fact]
    public void Voucher_limit_and_coupon_terms_are_enforced()
    {
        Offer[] coupon = [Make(OfferKind.Coupon, 100, DiscountCalculation.FixedAmount)];
        Assert.Equal(2850, Best([], Buy(3000), vouchers: [Voucher(10, 500, 1500)]).Payable);
        Assert.Equal(850, Best(coupon, Buy(1000), vouchers: [Voucher(10, 500, 1000, coupons: true)]).Payable);
        Assert.Equal(900, Best(coupon, Buy(1000), vouchers: [Voucher(10, 500, 1000)]).Payable);
    }

    [Fact]
    public void A_flat_discount_never_makes_the_price_negative() =>
        Assert.Equal(20, Best([Make(OfferKind.Coupon, 500, DiscountCalculation.FixedAmount)], Buy(300, 20)).Payable);
}
