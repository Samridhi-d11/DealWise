using DealWise.Domain.Cards;
using DealWise.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class UserCardConfiguration : IEntityTypeConfiguration<UserCard>
{
    public void Configure(EntityTypeBuilder<UserCard> row)
    {
        row.ToTable("user_cards", table =>
        {
            table.HasCheckConstraint("ck_user_cards_active", "is_active IN (0, 1)");
        });
        row.Property(x => x.Nickname).HasMaxLength(UserCard.MaximumNicknameLength);
        row.HasIndex(x => x.PublicId).IsUnique();
        row.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        row.HasOne<CardProduct>().WithMany().HasForeignKey(x => x.CardProductId)
            .OnDelete(DeleteBehavior.Restrict);
        row.HasOne<CardProductNetwork>().WithMany()
            .HasForeignKey(x => new { x.CardProductId, x.CardNetworkId })
            .OnDelete(DeleteBehavior.Restrict);
        row.Property<long>("NetworkKey")
            .HasComputedColumnSql("COALESCE(card_network_id, 0)", stored: false);
        row.HasIndex(nameof(UserCard.UserId), nameof(UserCard.CardProductId), "NetworkKey").IsUnique();
    }
}
