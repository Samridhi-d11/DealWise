using DealWise.Domain.Shared;

namespace DealWise.Domain.Lists;

public sealed class ShoppingList(long userId, string name, decimal? budgetAmount) : AuditableEntity
{
    public const int MaximumPerUser = 20;
    public const int MaximumItems = 20;
    public const int MaximumNameLength = 80;
    public const int MaximumBudget = 10_000_000;

    public Guid PublicId { get; private set; } = Guid.NewGuid();
    public long UserId { get; private set; } = userId;
    public string Name { get; private set; } = ValidName(name);
    public decimal? BudgetAmount { get; private set; } = ValidBudget(budgetAmount);

    public void Update(string name, decimal? budget) => (Name, BudgetAmount) = (ValidName(name), ValidBudget(budget));

    private static string ValidName(string name) =>
        !string.IsNullOrWhiteSpace(name) && name.Length <= MaximumNameLength
            ? name : throw new ArgumentException("A list needs a name of up to 80 characters.", nameof(name));

    private static decimal? ValidBudget(decimal? budget) =>
        budget is null or (>= 1 and <= MaximumBudget)
            ? budget : throw new ArgumentOutOfRangeException(nameof(budget));
}
