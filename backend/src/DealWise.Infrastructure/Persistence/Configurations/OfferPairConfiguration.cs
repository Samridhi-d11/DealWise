using DealWise.Domain.Savings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class OfferPairConfiguration : IEntityTypeConfiguration<OfferPair>
{
    public void Configure(EntityTypeBuilder<OfferPair> row)
    {
        // MySQL forbids a check on a cascading foreign key column, so the import orders each pair.
        row.ToTable("offer_stacking_rules");
        row.HasKey(x => new { x.OfferId, x.OtherOfferId });
        row.HasOne<Offer>().WithMany().HasForeignKey(x => x.OfferId).OnDelete(DeleteBehavior.Cascade);
        row.HasOne<Offer>().WithMany().HasForeignKey(x => x.OtherOfferId).OnDelete(DeleteBehavior.Cascade);
    }
}
