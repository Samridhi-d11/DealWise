using DealWise.Domain.Products;

namespace DealWise.Application.Savings;

// Latest usable observation of a variant at one store. Sold-out listings are left out.
// Delivery is null when the store did not state it. Such a price is only a part of the full cost.
public sealed record CurrentPrice(Guid VariantId, long ProductId, long MerchantId, string Merchant, string Url,
    decimal Price, decimal? Delivery, DateTime ObservedAt, ProductKind? Kind = null)
{
    public bool IsComplete => Delivery is not null;
    public decimal KnownTotal => Price + (Delivery ?? 0);
}
