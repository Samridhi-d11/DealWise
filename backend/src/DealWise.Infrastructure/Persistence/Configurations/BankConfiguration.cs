using DealWise.Domain.Cards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class BankConfiguration : IEntityTypeConfiguration<Bank>
{
    public void Configure(EntityTypeBuilder<Bank> row)
    {
        row.ToTable("banks", table =>
        {
            table.HasCheckConstraint("ck_banks_active", "is_active IN (0, 1)");
            table.HasCheckConstraint("ck_banks_required", "TRIM(code) <> '' AND TRIM(name) <> ''");
        });
        row.Property(x => x.Code).HasMaxLength(64);
        row.Property(x => x.Name).HasMaxLength(160);
        row.HasIndex(x => x.Code).IsUnique();
        row.Property(x => x.LogoUrl).HasMaxLength(2048);
    }
}
