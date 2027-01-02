using DealWise.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> row)
    {
        // An empty key is valid. It means the product has no distinguishing attributes.
        row.ToTable("product_variants");
        row.Property(x => x.VariantKey).HasMaxLength(200);
        row.Property(x => x.Label).HasMaxLength(200);
        row.HasIndex(x => x.PublicId).IsUnique();
        row.HasIndex(x => new { x.ProductId, x.VariantKey }).IsUnique();
        row.HasOne<Product>().WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
    }
}
