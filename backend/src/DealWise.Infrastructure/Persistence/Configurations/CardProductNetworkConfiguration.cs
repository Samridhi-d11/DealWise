using DealWise.Domain.Cards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class CardProductNetworkConfiguration : IEntityTypeConfiguration<CardProductNetwork>
{
    public void Configure(EntityTypeBuilder<CardProductNetwork> row)
    {
        row.ToTable("card_product_networks");
        row.HasKey(x => new { x.CardProductId, x.CardNetworkId });
        row.HasOne<CardProduct>().WithMany().HasForeignKey(x => x.CardProductId)
            .OnDelete(DeleteBehavior.Restrict);
        row.HasOne<CardNetwork>().WithMany().HasForeignKey(x => x.CardNetworkId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
