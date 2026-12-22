using DealWise.Domain.Shared;

namespace DealWise.Domain.Lists;

public sealed class ShoppingList(long userId, string name, decimal? budgetAmount) : AuditableEntity
{
    public const int MaximumItems = 20;

    public Guid PublicId { get; private set; } = Guid.NewGuid();
    public long UserId { get; private set; } = userId;
    public string Name { get; private set; } = name;
    public decimal? BudgetAmount { get; private set; } = budgetAmount;

    public void Update(string name, decimal? budget) => (Name, BudgetAmount) = (name, budget);
}
