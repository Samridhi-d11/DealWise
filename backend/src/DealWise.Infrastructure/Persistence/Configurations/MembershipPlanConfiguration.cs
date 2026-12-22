using DealWise.Domain.Memberships;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class MembershipPlanConfiguration : IEntityTypeConfiguration<MembershipPlan>
{
    public void Configure(EntityTypeBuilder<MembershipPlan> row)
    {
        row.ToTable("membership_plans", table =>
        {
            table.HasCheckConstraint("ck_membership_plans_active", "is_active IN (0, 1)");
            table.HasCheckConstraint("ck_membership_plans_required", "TRIM(code) <> '' AND TRIM(name) <> ''");
        });
        row.Property(x => x.Code).HasMaxLength(64);
        row.Property(x => x.Name).HasMaxLength(160);
        row.HasIndex(x => new { x.MerchantId, x.Code }).IsUnique();
        row.HasOne<Merchant>().WithMany().HasForeignKey(x => x.MerchantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
