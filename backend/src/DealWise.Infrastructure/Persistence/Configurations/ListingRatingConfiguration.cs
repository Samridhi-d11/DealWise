using DealWise.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class ListingRatingConfiguration : IEntityTypeConfiguration<ListingRating>
{
    public void Configure(EntityTypeBuilder<ListingRating> row)
    {
        row.ToTable("listing_ratings", table =>
        {
            table.HasCheckConstraint("ck_listing_ratings_value", "rating_value > 0 AND rating_value <= 5");
            table.HasCheckConstraint("ck_listing_ratings_count", "rating_count > 0");
        });
        row.Property(x => x.Provider).HasMaxLength(32);
        row.Property(x => x.Value).HasColumnName("rating_value").HasPrecision(3, 2);
        row.Property(x => x.Count).HasColumnName("rating_count");
        row.HasIndex(x => x.MerchantListingId).IsUnique();
        row.HasOne<MerchantListing>().WithMany().HasForeignKey(x => x.MerchantListingId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
