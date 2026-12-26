using DealWise.Domain.Memberships;
using DealWise.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class MerchantListingConfiguration : IEntityTypeConfiguration<MerchantListing>
{
    public void Configure(EntityTypeBuilder<MerchantListing> row)
    {
        row.ToTable("merchant_listings", table =>
            table.HasCheckConstraint("ck_merchant_listings_url", "product_url LIKE 'https://%'"));
        row.Property(x => x.ExternalId).HasMaxLength(400).UseCollation("utf8mb4_bin");
        row.Property(x => x.ProductUrl).HasMaxLength(2048);
        row.Property(x => x.Title).HasMaxLength(300);
        row.HasIndex(x => new { x.MerchantId, x.ExternalId }).IsUnique();
        row.HasOne<Merchant>().WithMany().HasForeignKey(x => x.MerchantId).OnDelete(DeleteBehavior.Restrict);
        row.HasOne<ProductVariant>().WithMany().HasForeignKey(x => x.ProductVariantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
