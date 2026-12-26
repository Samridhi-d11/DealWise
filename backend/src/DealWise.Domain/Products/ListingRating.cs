using DealWise.Domain.Shared;

namespace DealWise.Domain.Products;

// The latest rating one store shows on one page. Ratings from different stores are never averaged.
public sealed class ListingRating(long merchantListingId, string provider, decimal value, int count,
    DateTime observedAt) : BaseEntity
{
    public const decimal Highest = 5;

    public long MerchantListingId { get; private set; } = merchantListingId;
    public string Provider { get; private set; } = provider;
    public decimal Value { get; private set; } = value;
    public int Count { get; private set; } = count;
    public DateTime ObservedAt { get; private set; } = observedAt;

    public void Update(string provider, decimal value, int count, DateTime observedAt) =>
        (Provider, Value, Count, ObservedAt) = (provider, value, count, observedAt);
}
