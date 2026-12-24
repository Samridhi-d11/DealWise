using DealWise.Domain.Products;

namespace DealWise.Application.Savings;

// Latest usable observation of a variant at one store. Unknown delivery and sold-out listings are left out.
public sealed record CurrentPrice(Guid VariantId, long ProductId, long MerchantId, string Merchant, string Url,
    decimal Price, decimal Delivery, DateTime ObservedAt, ProductKind? Kind = null);
