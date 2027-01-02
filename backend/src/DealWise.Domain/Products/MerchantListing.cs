using DealWise.Domain.Shared;

namespace DealWise.Domain.Products;

// Only exact matches are stored, so every listing belongs to one variant.
public sealed class MerchantListing(long merchantId, long productVariantId, string externalId,
    string productUrl, string title) : AuditableEntity
{
    public long MerchantId { get; private set; } = merchantId;
    public long ProductVariantId { get; private set; } = productVariantId;
    public string ExternalId { get; private set; } = externalId;
    public string ProductUrl { get; private set; } = productUrl;
    public string Title { get; private set; } = title;
}
