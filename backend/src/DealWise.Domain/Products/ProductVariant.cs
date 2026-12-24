using DealWise.Domain.Shared;

namespace DealWise.Domain.Products;

public sealed class ProductVariant(long productId, string variantKey, string label) : AuditableEntity
{
    public Guid PublicId { get; private set; } = Guid.NewGuid();
    public long ProductId { get; private set; } = productId;
    public string VariantKey { get; private set; } = variantKey;
    public string Label { get; private set; } = label;
}
