using DealWise.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal static class AccountModel
{
    internal static void ConfigureIdentity(this ModelBuilder model)
    {
        var user = model.Entity<ApplicationUser>();
        user.ToTable("users");
        user.Property(x => x.FullName).HasMaxLength(150).IsRequired();
        user.Property(x => x.PhoneNumber).HasMaxLength(20).IsRequired();
        user.Property(x => x.Email).HasMaxLength(256).IsRequired();
        user.Property(x => x.NormalizedEmail).HasMaxLength(256).IsRequired();
        user.Property(x => x.UserName).HasMaxLength(256).IsRequired();
        user.Property(x => x.NormalizedUserName).HasMaxLength(256).IsRequired();
        user.Property(x => x.LockoutEnd).HasConversion(
            value => value.HasValue ? value.Value.UtcDateTime : (DateTime?)null,
            value => value.HasValue ? new DateTimeOffset(value.Value, TimeSpan.Zero) : null)
            .HasColumnType("datetime(6)");
        user.HasIndex(x => x.NormalizedEmail).IsUnique().HasDatabaseName("uq_users_normalized_email");
        user.HasIndex(x => x.NormalizedUserName).IsUnique().HasDatabaseName("uq_users_normalized_user_name");
        user.Property(x => x.ConcurrencyStamp).IsConcurrencyToken();
    }
}
