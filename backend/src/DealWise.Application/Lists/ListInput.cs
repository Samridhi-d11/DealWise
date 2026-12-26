using System.ComponentModel.DataAnnotations;
using DealWise.Application.Validation;
using DealWise.Domain.Lists;

namespace DealWise.Application.Lists;

public sealed record ListInput(
    [Required, MaxLength(ShoppingList.MaximumNameLength), RegularExpression(TextPatterns.ListName)] string Name,
    [Rupees(1, ShoppingList.MaximumBudget)] decimal? Budget);

public sealed record ItemInput(Guid VariantId, [Range(1, ShoppingListItem.MaximumQuantity)] int Quantity);

public sealed record QuantityInput([Range(1, ShoppingListItem.MaximumQuantity)] int Quantity);
