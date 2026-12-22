using DealWise.Domain.Shared;

namespace DealWise.Domain.Lists;

public sealed class ShoppingListItem(long shoppingListId, long productVariantId, int quantity) : AuditableEntity
{
    public long ShoppingListId { get; private set; } = shoppingListId;
    public long ProductVariantId { get; private set; } = productVariantId;
    public int Quantity { get; private set; } = quantity;

    public void ChangeQuantity(int quantity) => Quantity = quantity;
}
