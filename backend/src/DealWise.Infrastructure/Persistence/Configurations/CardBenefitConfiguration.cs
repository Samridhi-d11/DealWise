using DealWise.Domain.Benefits;
using DealWise.Domain.Cards;
using DealWise.Domain.Memberships;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class CardBenefitConfiguration : IEntityTypeConfiguration<CardBenefit>
{
    public void Configure(EntityTypeBuilder<CardBenefit> row)
    {
        row.ToTable("card_benefits", table =>
        {
            // A check that evaluates to NULL passes in MySQL, so optional columns are coalesced.
            table.HasCheckConstraint("ck_card_benefits_required",
                "TRIM(benefit_code) <> '' AND TRIM(source_url) <> ''");
            table.HasCheckConstraint("ck_card_benefits_calculation",
                "(calculation = 1 AND benefit_value BETWEEN 0 AND 100 AND spend_unit IS NULL) OR " +
                "(calculation = 2 AND benefit_value >= 0 AND COALESCE(spend_unit, 0) > 0 " +
                "AND reward_program_id IS NOT NULL)");
            table.HasCheckConstraint("ck_card_benefits_cap",
                "(maximum_benefit IS NULL AND cap_period IS NULL) OR " +
                "(COALESCE(maximum_benefit, 0) > 0 AND COALESCE(cap_period, 0) BETWEEN 1 AND 4)");
            table.HasCheckConstraint("ck_card_benefits_channel", "spend_channel BETWEEN 0 AND 2");
            table.HasCheckConstraint("ck_card_benefits_minimum", "minimum_spend IS NULL OR minimum_spend >= 0");
            table.HasCheckConstraint("ck_card_benefits_window", "valid_until IS NULL OR valid_until > valid_from");
        });
        row.Property(x => x.BenefitCode).HasMaxLength(64);
        row.Property(x => x.SourceUrl).HasMaxLength(2048);
        row.Property(x => x.Calculation).HasConversion<short>();
        row.Property(x => x.CapPeriod).HasConversion<short?>();
        row.Property(x => x.SpendChannel).HasConversion<short>();
        row.Property(x => x.BenefitValue).HasPrecision(18, 6);
        row.Property(x => x.SpendUnit).HasPrecision(18, 2);
        row.Property(x => x.MinimumSpend).HasPrecision(18, 2);
        row.Property(x => x.MaximumBenefit).HasPrecision(18, 2);
        row.HasIndex(x => new { x.CardProductId, x.BenefitCode, x.ValidFrom }).IsUnique();
        row.HasOne<CardProduct>().WithMany().HasForeignKey(x => x.CardProductId).OnDelete(DeleteBehavior.Restrict);
        row.HasOne<Merchant>().WithMany().HasForeignKey(x => x.MerchantId).OnDelete(DeleteBehavior.Restrict);
        row.HasOne<MembershipPlan>().WithMany().HasForeignKey(x => x.MembershipPlanId)
            .OnDelete(DeleteBehavior.Restrict);
        row.HasOne<RewardProgram>().WithMany().HasForeignKey(x => x.RewardProgramId).OnDelete(DeleteBehavior.Restrict);
    }
}
