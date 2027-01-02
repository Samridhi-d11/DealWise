using DealWise.Domain.Memberships;
using DealWise.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class UserMembershipConfiguration : IEntityTypeConfiguration<UserMembership>
{
    public void Configure(EntityTypeBuilder<UserMembership> row)
    {
        row.ToTable("user_memberships");
        // The MySQL reader exposes a populated DATE as DateTime. Keep the domain date-only.
        row.Property(x => x.ExpiresOn).HasConversion<DateTime>(
            date => date!.Value.ToDateTime(TimeOnly.MinValue),
            value => DateOnly.FromDateTime(value)).HasColumnType("date");
        row.HasIndex(x => new { x.UserId, x.MembershipPlanId }).IsUnique();
        row.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        row.HasOne<MembershipPlan>().WithMany().HasForeignKey(x => x.MembershipPlanId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
