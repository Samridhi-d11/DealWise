using DealWise.Domain.Accounts;
using DealWise.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class UserAddressConfiguration : IEntityTypeConfiguration<UserAddress>
{
    public void Configure(EntityTypeBuilder<UserAddress> address)
    {
        address.ToTable("user_addresses", table =>
        {
            table.HasCheckConstraint("ck_user_addresses_pin", "postal_code REGEXP '^[1-9][0-9]{5}$'");
            table.HasCheckConstraint("ck_user_addresses_type", "address_type IN (1, 2, 3)");
            table.HasCheckConstraint("ck_user_addresses_default", "is_default IN (0, 1)");
            table.HasCheckConstraint("ck_user_addresses_required",
                "TRIM(address_line_1) <> '' AND TRIM(city) <> '' AND TRIM(state) <> ''");
        });
        address.Property(a => a.CustomLabel).HasMaxLength(50);
        address.Property(a => a.AddressLine1).HasColumnName("address_line_1").HasMaxLength(200);
        address.Property(a => a.AddressLine2).HasColumnName("address_line_2").HasMaxLength(200);
        address.Property(a => a.AddressLine3).HasColumnName("address_line_3").HasMaxLength(200);
        address.Property(a => a.AddressLine4).HasColumnName("address_line_4").HasMaxLength(200);
        address.Property(a => a.City).HasMaxLength(100);
        address.Property(a => a.District).HasMaxLength(100);
        address.Property(a => a.State).HasMaxLength(100);
        address.Property(a => a.PostalCode).HasColumnType("char(6)");

        address.HasOne<ApplicationUser>().WithMany().HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Restrict);
        address.HasIndex(a => a.PublicId).IsUnique();
        address.Property<long?>("DefaultOwnerId")
            .HasComputedColumnSql("CASE WHEN is_default = 1 THEN user_id ELSE NULL END", stored: false);
        address.HasIndex("DefaultOwnerId").IsUnique();
    }
}
