using DealWise.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> token)
    {
        token.ToTable("refresh_tokens", table =>
        {
            table.HasCheckConstraint("ck_refresh_tokens_expiry", "expires_at > created_at");
            table.HasCheckConstraint("ck_refresh_tokens_hash", "OCTET_LENGTH(token_hash) = 32");
            table.HasCheckConstraint("ck_refresh_tokens_revocation",
                "revoked_at IS NULL OR revoked_at >= created_at");
            table.HasCheckConstraint("ck_refresh_tokens_rotation",
                "replaced_by_token_id IS NULL OR revoked_at IS NOT NULL");
        });
        token.Property(t => t.TokenHash).HasColumnType("varbinary(32)");
        token.Property(t => t.RevocationReason).HasMaxLength(64);
        token.HasIndex(t => t.TokenHash).IsUnique();
        token.HasIndex(t => t.ReplacedByTokenId).IsUnique();
        token.HasIndex(t => new { t.UserId, t.SessionId });
        token.HasIndex(t => t.TokenFamilyId);
        token.HasIndex(t => t.ExpiresAt);
        token.HasOne<ApplicationUser>().WithMany().HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Restrict);
        token.HasOne<RefreshToken>().WithOne().HasForeignKey<RefreshToken>(t => t.ReplacedByTokenId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
