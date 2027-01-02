using DealWise.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class AuthenticationEventConfiguration : IEntityTypeConfiguration<AuthenticationEvent>
{
    public void Configure(EntityTypeBuilder<AuthenticationEvent> entry)
    {
        entry.ToTable("authentication_events");
        entry.Property(e => e.FailureReasonCode).HasMaxLength(64);
        entry.Property(e => e.CorrelationId).HasMaxLength(128);
        entry.HasIndex(e => new { e.UserId, e.OccurredAt });
        entry.HasOne<ApplicationUser>().WithMany().HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
