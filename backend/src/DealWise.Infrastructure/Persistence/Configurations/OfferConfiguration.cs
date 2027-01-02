using DealWise.Domain.Cards;
using DealWise.Domain.Memberships;
using DealWise.Domain.Savings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class OfferConfiguration : IEntityTypeConfiguration<Offer>
{
    public void Configure(EntityTypeBuilder<Offer> row)
    {
        row.ToTable("offers", table =>
        {
            table.HasCheckConstraint("ck_offers_required",
                "TRIM(code) <> '' AND TRIM(title) <> '' AND source_url LIKE 'https://%'");
            // Bank offers name a bank. Only coupons carry a code to type at checkout.
            table.HasCheckConstraint("ck_offers_kind",
                "(kind = 1 AND bank_id IS NULL AND card_type IS NULL AND card_product_id IS NULL) OR " +
                "(kind IN (2, 3) AND bank_id IS NOT NULL AND coupon_code IS NULL)");
            table.HasCheckConstraint("ck_offers_discount",
                "discount_value > 0 AND (calculation = 2 OR (calculation = 1 AND discount_value <= 100))");
            table.HasCheckConstraint("ck_offers_limits",
                "COALESCE(minimum_order, 1) > 0 AND COALESCE(maximum_discount, 1) > 0");
            table.HasCheckConstraint("ck_offers_window", "valid_until IS NULL OR valid_until > valid_from");
        });
        row.Property(x => x.Code).HasMaxLength(64);
        row.Property(x => x.Title).HasMaxLength(200);
        row.Property(x => x.CouponCode).HasMaxLength(64);
        row.Property(x => x.EligibleKinds).HasMaxLength(200);
        row.Property(x => x.SourceUrl).HasMaxLength(2048);
        row.Property(x => x.Kind).HasConversion<short>();
        row.Property(x => x.CardType).HasConversion<short?>();
        row.Property(x => x.Calculation).HasConversion<short>();
        row.Property(x => x.DiscountValue).HasPrecision(18, 6);
        row.Property(x => x.MinimumOrder).HasPrecision(18, 2);
        row.Property(x => x.MaximumDiscount).HasPrecision(18, 2);
        row.HasIndex(x => new { x.Code, x.ValidFrom }).IsUnique();
        row.HasIndex(x => new { x.MerchantId, x.ValidFrom });
        row.HasOne<Merchant>().WithMany().HasForeignKey(x => x.MerchantId).OnDelete(DeleteBehavior.Restrict);
        row.HasOne<Bank>().WithMany().HasForeignKey(x => x.BankId).OnDelete(DeleteBehavior.Restrict);
        row.HasOne<CardProduct>().WithMany().HasForeignKey(x => x.CardProductId).OnDelete(DeleteBehavior.Restrict);
        row.HasOne<MembershipPlan>().WithMany().HasForeignKey(x => x.MembershipPlanId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
