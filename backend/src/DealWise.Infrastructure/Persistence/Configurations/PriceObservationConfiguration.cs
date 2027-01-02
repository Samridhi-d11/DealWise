using DealWise.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class PriceObservationConfiguration : IEntityTypeConfiguration<PriceObservation>
{
    public void Configure(EntityTypeBuilder<PriceObservation> row)
    {
        row.ToTable("listing_price_observations", table =>
        {
            table.HasCheckConstraint("ck_listing_price_observations_price", "listed_price > 0");
            table.HasCheckConstraint("ck_listing_price_observations_delivery",
                "delivery_charge IS NULL OR delivery_charge >= 0");
            table.HasCheckConstraint("ck_listing_price_observations_stock", "availability BETWEEN 0 AND 2");
        });
        row.Property(x => x.Provider).HasMaxLength(32);
        row.Property(x => x.ListedPrice).HasPrecision(18, 2);
        row.Property(x => x.DeliveryCharge).HasPrecision(18, 2);
        row.Property(x => x.Availability).HasConversion<short>();
        row.HasIndex(x => new { x.MerchantListingId, x.ObservedAt });
        row.HasOne<MerchantListing>().WithMany().HasForeignKey(x => x.MerchantListingId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
