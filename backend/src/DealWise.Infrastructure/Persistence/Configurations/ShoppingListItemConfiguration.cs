using DealWise.Domain.Lists;
using DealWise.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class ShoppingListItemConfiguration : IEntityTypeConfiguration<ShoppingListItem>
{
    public void Configure(EntityTypeBuilder<ShoppingListItem> row)
    {
        row.ToTable("shopping_list_items", table =>
            table.HasCheckConstraint("ck_shopping_list_items_quantity", "quantity BETWEEN 1 AND 10"));
        row.HasIndex(x => new { x.ShoppingListId, x.ProductVariantId }).IsUnique();
        row.HasOne<ShoppingList>().WithMany().HasForeignKey(x => x.ShoppingListId).OnDelete(DeleteBehavior.Cascade);
        row.HasOne<ProductVariant>().WithMany().HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
