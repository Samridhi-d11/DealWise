using DealWise.Application.Savings;
using DealWise.Application.Search;
using DealWise.Domain.Memberships;
using DealWise.Domain.Products;
using DealWise.Domain.Savings;
using DealWise.Infrastructure.Persistence;
using DealWise.Infrastructure.Search;
using Microsoft.EntityFrameworkCore;

namespace DealWise.Infrastructure.Savings;

internal sealed class SavingsReader(DealWiseDbContext db, IEnumerable<IProductSource> sources) : ISavingsReader
{
    // Invented review offers use this prefix and only apply while the sample source is active.
    internal const string SamplePrefix = "SAMPLE_";
    private readonly bool _sample = sources.Any(s => s.IsSample);

    public async Task<CurrentPrice[]> PricesAsync(
        IReadOnlyCollection<Guid> variants, DateTime since, CancellationToken token)
    {
        var rows = await (from o in db.Set<PriceObservation>().From(_sample)
                          join l in db.Set<MerchantListing>() on o.MerchantListingId equals l.Id
                          join v in db.Set<ProductVariant>() on l.ProductVariantId equals v.Id
                          join m in db.Set<Merchant>() on l.MerchantId equals m.Id
                          where variants.Contains(v.PublicId) && o.ObservedAt >= since && m.IsActive
                          select new
                          {
                              Observation = o, v.PublicId, v.ProductId, l.MerchantId, m.Name, l.ProductUrl, l.Title
                          })
            .AsNoTracking().ToListAsync(token);
        return rows.GroupBy(r => r.Observation.MerchantListingId)
            .Select(g => g.MaxBy(r => (r.Observation.ObservedAt, r.Observation.Id))!)
            .Where(r => r.Observation.Availability != Availability.OutOfStock)
            .Select(r => new CurrentPrice(r.PublicId, r.ProductId, r.MerchantId, r.Name, r.ProductUrl,
                r.Observation.ListedPrice, r.Observation.DeliveryCharge,
                DateTime.SpecifyKind(r.Observation.ObservedAt, DateTimeKind.Utc), ProductKinds.Read(r.Title)))
            .ToArray();
    }

    public async Task<OfferBook> OffersAsync(
        IReadOnlyCollection<long> merchants, DateTime instant, CancellationToken token)
    {
        var offers = await ActiveOffers(merchants, instant).ToListAsync(token);
        var ids = offers.Select(o => o.Id).ToArray();
        var products = await db.Set<OfferProduct>().AsNoTracking()
            .Where(p => ids.Contains(p.OfferId)).ToListAsync(token);
        var pairs = await db.Set<OfferPair>().AsNoTracking().Where(p => ids.Contains(p.OfferId)).ToListAsync(token);
        var vouchers = await ActiveVouchers(merchants, instant).ToListAsync(token);
        return new OfferBook(offers, products, pairs, vouchers);
    }

    private IQueryable<Offer> ActiveOffers(IReadOnlyCollection<long> merchants, DateTime instant) =>
        db.Set<Offer>().AsNoTracking().Where(o => merchants.Contains(o.MerchantId)
            && o.ValidFrom <= instant && (o.ValidUntil == null || o.ValidUntil > instant)
            && (_sample || !o.Code.StartsWith(SamplePrefix)));

    private IQueryable<VoucherOffer> ActiveVouchers(IReadOnlyCollection<long> merchants, DateTime instant) =>
        db.Set<VoucherOffer>().AsNoTracking().Where(v => merchants.Contains(v.MerchantId)
            && v.ValidFrom <= instant && (v.ValidUntil == null || v.ValidUntil > instant)
            && (_sample || !v.Code.StartsWith(SamplePrefix)));
}
