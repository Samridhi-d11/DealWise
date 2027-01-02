using DealWise.Domain.Memberships;
using DealWise.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class MerchantDomainConfiguration : IEntityTypeConfiguration<MerchantDomain>
{
    public void Configure(EntityTypeBuilder<MerchantDomain> row)
    {
        row.ToTable("merchant_domains", table =>
        {
            table.HasCheckConstraint("ck_merchant_domains_host", "TRIM(hostname) <> '' AND hostname = LOWER(hostname)");
            table.HasCheckConstraint("ck_merchant_domains_path", "path_prefix LIKE '/%'");
        });
        row.Property(x => x.Hostname).HasMaxLength(253);
        row.Property(x => x.PathPrefix).HasMaxLength(100);
        row.HasIndex(x => x.Hostname).IsUnique();
        row.HasOne<Merchant>().WithMany().HasForeignKey(x => x.MerchantId).OnDelete(DeleteBehavior.Restrict);
    }
}
