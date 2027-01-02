namespace DealWise.Domain.Savings;

public sealed class OfferBook(IReadOnlyList<Offer> offers, IReadOnlyList<OfferProduct> products,
    IReadOnlyList<OfferPair> pairs, IReadOnlyList<VoucherOffer> vouchers)
{
    private readonly ILookup<long, OfferProduct> _scope = products.ToLookup(p => p.OfferId);
    private readonly HashSet<(long, long)> _allowed = pairs
        .SelectMany(p => new[] { (p.OfferId, p.OtherOfferId), (p.OtherOfferId, p.OfferId) }).ToHashSet();

    public IEnumerable<Offer> For(Order order, DateTime instant, IReadOnlySet<long> plans) =>
        offers.Where(o => o.MerchantId == order.MerchantId && o.IsVerifiedOn(instant)
            && (o.MembershipPlanId is not { } plan || plans.Contains(plan)));

    public IEnumerable<VoucherOffer> VouchersFor(Order order, DateTime instant) =>
        vouchers.Where(v => v.MerchantId == order.MerchantId && v.IsVerifiedOn(instant));

    public bool Combine(Offer? first, Offer? second) =>
        first is null || second is null || _allowed.Contains((first.Id, second.Id));

    public decimal EligibleAmount(Offer offer, Order order)
    {
        var rules = _scope[offer.Id].ToArray();
        var excluded = rules.Where(r => r.IsExcluded).Select(r => r.ProductId).ToHashSet();
        var included = rules.Where(r => !r.IsExcluded).Select(r => r.ProductId).ToHashSet();
        return order.Lines.Where(line => offer.Covers(line.Kind) && !excluded.Contains(line.ProductId)
            && (included.Count == 0 || included.Contains(line.ProductId))).Sum(line => line.Amount);
    }
}
