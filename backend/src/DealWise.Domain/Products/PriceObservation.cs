using DealWise.Domain.Shared;

namespace DealWise.Domain.Products;

// Append-only. A later search adds a row and never rewrites what was seen before.
public sealed class PriceObservation(long merchantListingId, string provider, decimal listedPrice,
    decimal? deliveryCharge, Availability availability, DateTime observedAt) : BaseEntity
{
    public long MerchantListingId { get; private set; } = merchantListingId;
    public string Provider { get; private set; } = provider;
    public decimal ListedPrice { get; private set; } = listedPrice;
    public decimal? DeliveryCharge { get; private set; } = deliveryCharge;
    public Availability Availability { get; private set; } = availability;
    public DateTime ObservedAt { get; private set; } = observedAt;
}
