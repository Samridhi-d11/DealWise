using System.ComponentModel.DataAnnotations;
using DealWise.Domain.Lists;

namespace DealWise.Application.Lists;

public sealed record ListInput([Required, MaxLength(ShoppingList.MaximumNameLength)] string Name, [Range(1, ShoppingList.MaximumBudget)] decimal? Budget);

public sealed record ItemInput(Guid VariantId, [Range(1, ShoppingListItem.MaximumQuantity)] int Quantity);

public sealed record QuantityInput([Range(1, ShoppingListItem.MaximumQuantity)] int Quantity);
