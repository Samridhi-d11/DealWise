using DealWise.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> row)
    {
        row.ToTable("products", table =>
            table.HasCheckConstraint("ck_products_required", "TRIM(product_key) <> '' AND TRIM(name) <> ''"));
        row.Property(x => x.ProductKey).HasMaxLength(200);
        row.Property(x => x.Name).HasMaxLength(200);
        row.HasIndex(x => x.ProductKey).IsUnique();
        row.HasIndex(x => x.PublicId).IsUnique();
    }
}
