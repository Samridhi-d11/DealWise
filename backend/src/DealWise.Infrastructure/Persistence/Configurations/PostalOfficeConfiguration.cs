using DealWise.Domain.Accounts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class PostalOfficeConfiguration : IEntityTypeConfiguration<PostalOffice>
{
    public void Configure(EntityTypeBuilder<PostalOffice> office)
    {
        office.ToTable("postal_offices", table =>
            table.HasCheckConstraint("ck_postal_offices_pin", "postal_code REGEXP '^[1-9][0-9]{5}$'"));
        office.Property(o => o.ExternalOfficeId).HasMaxLength(128);
        office.Property(o => o.PostalCode).HasColumnType("char(6)");
        office.Property(o => o.OfficeName).HasMaxLength(200);
        office.Property(o => o.OfficeType).HasMaxLength(64);
        office.Property(o => o.Locality).HasMaxLength(100);
        office.Property(o => o.City).HasMaxLength(100);
        office.Property(o => o.District).HasMaxLength(100);
        office.Property(o => o.State).HasMaxLength(100);
        office.Property(o => o.Source).HasMaxLength(64);
        office.HasIndex(o => o.PostalCode);
        office.HasIndex(o => new { o.Source, o.ExternalOfficeId }).IsUnique();
    }
}
