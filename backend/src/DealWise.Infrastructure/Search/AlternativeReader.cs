using DealWise.Application.Alternatives;
using DealWise.Application.Search;
using DealWise.Domain.Memberships;
using DealWise.Domain.Products;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DealWise.Infrastructure.Search;

internal sealed class AlternativeReader(DealWiseDbContext db, IEnumerable<IProductSource> sources) : IAlternativeReader
{
    private const int MaximumRows = 500;
    private readonly bool _sample = sources.Any(s => s.IsSample);

    public Task<AlternativeListing[]> CurrentAsync(Guid variant, DateTime since, CancellationToken token) =>
        ReadAsync(db.Set<ProductVariant>().Where(v => v.PublicId == variant), since, 0, decimal.MaxValue, token);

    public Task<AlternativeListing[]> OthersAsync(AlternativeListing chosen, DateTime since, CancellationToken token) =>
        ReadAsync(db.Set<ProductVariant>().Where(v => v.ProductId != chosen.ProductId), since,
            chosen.Total * (1 - Comparable.PriceRange), chosen.Total * (1 + Comparable.PriceRange), token);

    private async Task<AlternativeListing[]> ReadAsync(IQueryable<ProductVariant> variants, DateTime since,
        decimal lowest, decimal highest, CancellationToken token)
    {
        var rows = await (from o in db.Set<PriceObservation>().From(_sample)
                          join l in db.Set<MerchantListing>() on o.MerchantListingId equals l.Id
                          join v in variants on l.ProductVariantId equals v.Id
                          join p in db.Set<Product>() on v.ProductId equals p.Id
                          join m in db.Set<Merchant>() on l.MerchantId equals m.Id
                          join r in db.Set<ListingRating>() on l.Id equals r.MerchantListingId into ratings
                          from rating in ratings.DefaultIfEmpty()
                          where o.ObservedAt >= since && m.IsActive && o.DeliveryCharge != null
                              && o.Availability != Availability.OutOfStock
                              && !db.Set<PriceObservation>().Any(x => x.MerchantListingId == l.Id && x.Id > o.Id
                              && x.Provider != SampleHistory.Provider && x.Provider != KeepaPrices.Name)
                          orderby o.Id descending
                          select new { o, v, p, l, m.Name, rating }).AsNoTracking().Take(MaximumRows).ToListAsync(token);
        return rows.Select(x => new AlternativeListing(x.v.PublicId, x.p.Id, x.p.Name, x.v.Label, x.v.VariantKey, x.l.Title,
                x.Name, x.o.ListedPrice + x.o.DeliveryCharge!.Value, x.rating?.Value, x.rating?.Count,
                DateTime.SpecifyKind(x.o.ObservedAt, DateTimeKind.Utc)))
            .Where(x => x.Total >= lowest && x.Total <= highest).ToArray();
    }
}
