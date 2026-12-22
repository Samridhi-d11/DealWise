using DealWise.Domain.Cards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class CardNetworkConfiguration : IEntityTypeConfiguration<CardNetwork>
{
    public void Configure(EntityTypeBuilder<CardNetwork> row)
    {
        row.ToTable("card_networks", table =>
        {
            table.HasCheckConstraint("ck_card_networks_active", "is_active IN (0, 1)");
            table.HasCheckConstraint("ck_card_networks_required", "TRIM(code) <> '' AND TRIM(name) <> ''");
        });
        row.Property(x => x.Code).HasMaxLength(64);
        row.Property(x => x.Name).HasMaxLength(160);
        row.HasIndex(x => x.Code).IsUnique();
    }
}
