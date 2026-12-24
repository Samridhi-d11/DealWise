using DealWise.Domain.Products;

namespace DealWise.Domain.Lists;

public sealed record ItemPrice(long MerchantId, decimal UnitPrice, decimal Delivery);

// The whole quantity of an item goes to one store.
public sealed record BasketItem(Guid Id, long ProductId, int Quantity, IReadOnlyList<ItemPrice> Prices,
    ProductKind? Kind = null);
