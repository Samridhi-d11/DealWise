using DealWise.Domain.Shared;

namespace DealWise.Domain.Saved;

public sealed class WishlistItem(long userId, long productVariantId) : AuditableEntity
{
    public const int Maximum = 100;

    public long UserId { get; private set; } = userId;
    public long ProductVariantId { get; private set; } = productVariantId;
}
