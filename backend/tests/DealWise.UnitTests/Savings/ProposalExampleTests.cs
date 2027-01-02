using DealWise.Application.Benefits;
using DealWise.Application.Savings;
using DealWise.Domain.Benefits;
using DealWise.Domain.Cards;
using DealWise.Domain.Savings;

namespace DealWise.UnitTests.Savings;

// The worked money examples of the project proposal, run through the same code as the savings page.
public sealed class ProposalExampleTests
{
    private const long RetailerA = 1, RetailerB = 2, Hdfc = 7, Sbi = 8, Member = 50;
    private const long CouponId = 1, HdfcOfferId = 2, SbiOfferId = 3;
    private static readonly Guid Phone = Guid.NewGuid();
    private static readonly DateTime Start = DateTime.UtcNow.AddDays(-1);

    [Fact]
    public async Task A_dearer_listing_wins_when_its_discounts_make_it_cheaper()
    {
        var discount = Discount(CouponId, OfferKind.Coupon, 4000, RetailerB);
        var cashback = Discount(HdfcOfferId, OfferKind.BankCashback, 2000, RetailerB, Hdfc);
        var stores = await CompareAsync([Price(RetailerA, 50000), Price(RetailerB, 53000)], [discount, cashback],
            [new OfferPair(CouponId, HdfcOfferId)], [Card(Hdfc)]);
        Assert.Equal([("Retailer 2", 53000m, 49000m, 2000m, 47000m), ("Retailer 1", 50000m, 50000m, 0m, 50000m)],
            stores.Select(s => (s.Merchant, s.Listed, s.Payable, s.Later, s.Effective)));
    }

    // The INR 1,000 membership discount is already in the price: 50,000 becomes a member price of 49,000.
    // Offers join in pairs, so a separate membership discount can't yet join a coupon and a bank offer.
    [Theory]
    [InlineData(new[] { Hdfc }, 45000)]
    [InlineData(new[] { Sbi }, 44000)]
    [InlineData(new[] { Hdfc, Sbi }, 44000)]
    public async Task Sbi_with_the_coupon_beats_the_larger_hdfc_discount(long[] banks, decimal payable)
    {
        var store = Assert.Single(await CompareAsync([Price(RetailerA, 49000)], BankOffers, SbiJoinsCoupon,
            banks.Select(bank => Card(bank)).ToArray()));
        Assert.Equal((payable, payable), (store.Payable, store.Effective));
    }

    [Theory]
    [InlineData(Hdfc, false, 46000, 46000)]
    [InlineData(Sbi, false, 45000, 43650)]
    [InlineData(Sbi, true, 45000, 42750)]
    public async Task A_membership_raises_the_sbi_cashback(long bank, bool isMember, decimal payable, decimal effective)
    {
        CardBenefit[] rates = bank == Sbi ? [Rate(3), Rate(5, Member)] : [];
        var store = Assert.Single(await CompareAsync([Price(RetailerA, 50000)], BankOffers, SbiJoinsCoupon,
            [Card(bank, rates)], isMember));
        Assert.Equal((payable, effective), (store.Payable, store.Effective));
    }

    private static Offer[] BankOffers =>
    [
        Discount(CouponId, OfferKind.Coupon, 2000), Discount(HdfcOfferId, OfferKind.BankInstant, 4000, bank: Hdfc),
        Discount(SbiOfferId, OfferKind.BankInstant, 3000, bank: Sbi)
    ];

    private static OfferPair[] SbiJoinsCoupon => [new(CouponId, SbiOfferId)];

    private static Task<StoreSaving[]> CompareAsync(CurrentPrice[] prices, Offer[] offers, OfferPair[] pairs,
        WalletCard[] cards, bool isMember = false) =>
        new CompareSavings(new Reader(prices, new OfferBook(offers, [], pairs, [])), new Wallets(cards, isMember),
            TimeProvider.System).ExecuteAsync(1, Phone, default);

    private static CurrentPrice Price(long store, decimal amount) =>
        new(Phone, 10, store, "Retailer " + store, "https://example.invalid", amount, 0, DateTime.UtcNow);

    private static Offer Discount(long id, OfferKind kind, decimal amount, long store = RetailerA, long? bank = null)
    {
        var offer = new Offer
        {
            MerchantId = store, Code = $"OFFER{id}", Title = "Fixture", Kind = kind, BankId = bank,
            Calculation = DiscountCalculation.FixedAmount, DiscountValue = amount, ValidFrom = Start,
            VerifiedAt = Start, SourceUrl = "https://example.invalid"
        };
        typeof(Domain.Shared.BaseEntity).GetProperty("Id")!.SetValue(offer, id);
        return offer;
    }

    private static WalletCard Card(long bank, params CardBenefit[] rates) =>
        new(Guid.NewGuid(), bank, bank, "Bank " + bank, "Card", CardType.Credit, null, rates);

    private static CardBenefit Rate(decimal percent, long? plan = null) => new()
    {
        CardProductId = Sbi, MembershipPlanId = plan, BenefitCode = $"RATE{percent}", BenefitValue = percent,
        Calculation = BenefitCalculation.Percentage, ValidFrom = Start, VerifiedAt = Start,
        SourceUrl = "https://example.invalid"
    };

    private sealed class Reader(CurrentPrice[] prices, OfferBook book) : ISavingsReader
    {
        public Task<CurrentPrice[]> PricesAsync(IReadOnlyCollection<Guid> variants, DateTime since,
            CancellationToken token) => Task.FromResult(prices);

        public Task<OfferBook> OffersAsync(IReadOnlyCollection<long> merchants, DateTime instant,
            CancellationToken token) => Task.FromResult(book);
    }

    private sealed class Wallets(WalletCard[] cards, bool isMember) : IWalletReader
    {
        public Task<Wallet> ReadAsync(long owner, CancellationToken token) =>
            Task.FromResult(new Wallet(cards, isMember ? new HashSet<long> { Member } : [],
                new Dictionary<long, RewardProgram>(), new Dictionary<long, WalletPlan>()));

        public Task<long?> FindMerchantAsync(string code, CancellationToken token) => throw new NotSupportedException();
    }
}
