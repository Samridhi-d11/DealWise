using DealWise.Domain.Cards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class CardProductConfiguration : IEntityTypeConfiguration<CardProduct>
{
    public void Configure(EntityTypeBuilder<CardProduct> row)
    {
        row.ToTable("card_products", table =>
        {
            table.HasCheckConstraint("ck_card_products_active", "is_active IN (0, 1)");
            table.HasCheckConstraint("ck_card_products_required", "TRIM(code) <> '' AND TRIM(name) <> ''");
            table.HasCheckConstraint("ck_card_products_type", "card_type IN (1, 2)");
            table.HasCheckConstraint("ck_card_products_source", "TRIM(source_url) <> ''");
        });
        row.Property(x => x.Code).HasMaxLength(64);
        row.Property(x => x.Name).HasMaxLength(160);
        row.HasIndex(x => new { x.BankId, x.Code }).IsUnique();
        row.Property(x => x.SourceUrl).HasMaxLength(2048);
        row.Property(x => x.CardType).HasConversion<short>();
        row.HasOne<Bank>().WithMany().HasForeignKey(x => x.BankId).OnDelete(DeleteBehavior.Restrict);
    }
}
