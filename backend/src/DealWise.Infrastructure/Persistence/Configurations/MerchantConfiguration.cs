using DealWise.Domain.Memberships;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class MerchantConfiguration : IEntityTypeConfiguration<Merchant>
{
    public void Configure(EntityTypeBuilder<Merchant> row)
    {
        row.ToTable("merchants", table =>
        {
            table.HasCheckConstraint("ck_merchants_active", "is_active IN (0, 1)");
            table.HasCheckConstraint("ck_merchants_required", "TRIM(code) <> '' AND TRIM(name) <> ''");
        });
        row.Property(x => x.Code).HasMaxLength(64);
        row.Property(x => x.Name).HasMaxLength(160);
        row.Property(x => x.WebsiteUrl).HasMaxLength(2048);
        row.HasIndex(x => x.Code).IsUnique();
    }
}
