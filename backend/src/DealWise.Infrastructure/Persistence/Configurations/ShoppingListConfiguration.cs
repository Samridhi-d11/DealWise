using DealWise.Domain.Lists;
using DealWise.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class ShoppingListConfiguration : IEntityTypeConfiguration<ShoppingList>
{
    public void Configure(EntityTypeBuilder<ShoppingList> row)
    {
        row.ToTable("shopping_lists", table =>
        {
            table.HasCheckConstraint("ck_shopping_lists_name", "TRIM(name) <> ''");
            table.HasCheckConstraint("ck_shopping_lists_budget", "COALESCE(budget_amount, 1) > 0");
        });
        row.Property(x => x.Name).HasMaxLength(ShoppingList.MaximumNameLength);
        row.Property(x => x.BudgetAmount).HasPrecision(18, 2);
        row.HasIndex(x => x.PublicId).IsUnique();
        row.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
