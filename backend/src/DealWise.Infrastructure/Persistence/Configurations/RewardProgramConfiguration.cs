using DealWise.Domain.Benefits;
using DealWise.Domain.Cards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class RewardProgramConfiguration : IEntityTypeConfiguration<RewardProgram>
{
    public void Configure(EntityTypeBuilder<RewardProgram> row)
    {
        row.ToTable("reward_programs", table =>
        {
            table.HasCheckConstraint("ck_reward_programs_required", "TRIM(code) <> '' AND TRIM(name) <> ''");
            table.HasCheckConstraint("ck_reward_programs_rate", "inr_per_point IS NULL OR inr_per_point > 0");
        });
        row.Property(x => x.Code).HasMaxLength(64);
        row.Property(x => x.Name).HasMaxLength(160);
        row.Property(x => x.InrPerPoint).HasPrecision(18, 6);
        row.Property(x => x.SourceUrl).HasMaxLength(2048);
        row.HasIndex(x => new { x.BankId, x.Code }).IsUnique();
        row.HasOne<Bank>().WithMany().HasForeignKey(x => x.BankId).OnDelete(DeleteBehavior.Restrict);
    }
}
