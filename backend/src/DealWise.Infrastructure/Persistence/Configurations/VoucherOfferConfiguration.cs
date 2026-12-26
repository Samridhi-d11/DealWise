using DealWise.Domain.Cards;
using DealWise.Domain.Memberships;
using DealWise.Domain.Savings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class VoucherOfferConfiguration : IEntityTypeConfiguration<VoucherOffer>
{
    public void Configure(EntityTypeBuilder<VoucherOffer> row)
    {
        row.ToTable("voucher_offers", table =>
        {
            table.HasCheckConstraint("ck_voucher_offers_required",
                "TRIM(code) <> '' AND TRIM(seller) <> '' AND source_url LIKE 'https://%'");
            table.HasCheckConstraint("ck_voucher_offers_value",
                "discount_percent > 0 AND discount_percent < 100 AND denomination > 0 " +
                "AND maximum_face_value >= denomination");
            table.HasCheckConstraint("ck_voucher_offers_limit",
                "monthly_limit IS NULL OR monthly_limit >= denomination");
            table.HasCheckConstraint("ck_voucher_offers_window", "valid_until IS NULL OR valid_until > valid_from");
        });
        row.Property(x => x.Code).HasMaxLength(64);
        row.Property(x => x.Seller).HasMaxLength(160);
        row.Property(x => x.SourceUrl).HasMaxLength(2048);
        row.Property(x => x.DiscountPercent).HasPrecision(18, 6);
        row.Property(x => x.Denomination).HasPrecision(18, 2);
        row.Property(x => x.MaximumFaceValue).HasPrecision(18, 2);
        row.Property(x => x.MonthlyLimit).HasPrecision(18, 2);
        row.HasIndex(x => new { x.Code, x.ValidFrom }).IsUnique();
        row.HasIndex(x => new { x.MerchantId, x.ValidFrom });
        row.HasOne<Merchant>().WithMany().HasForeignKey(x => x.MerchantId).OnDelete(DeleteBehavior.Restrict);
        row.HasOne<Bank>().WithMany().HasForeignKey(x => x.BankId).OnDelete(DeleteBehavior.Restrict);
    }
}
