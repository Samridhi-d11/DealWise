using DealWise.Domain.Shared;

namespace DealWise.Domain.Lists;

public sealed class ShoppingListItem(long shoppingListId, long productVariantId, int quantity) : AuditableEntity
{
    public const int MaximumQuantity = 10;

    public long ShoppingListId { get; private set; } = shoppingListId;
    public long ProductVariantId { get; private set; } = productVariantId;
    public int Quantity { get; private set; } = ValidQuantity(quantity);

    public void ChangeQuantity(int quantity) => Quantity = ValidQuantity(quantity);

    private static int ValidQuantity(int quantity) =>
        quantity is >= 1 and <= MaximumQuantity ? quantity : throw new ArgumentOutOfRangeException(nameof(quantity));
}
