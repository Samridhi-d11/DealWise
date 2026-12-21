using DealWise.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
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
        user.Property(x => x.Email).IsRequired();
        user.Property(x => x.NormalizedEmail).IsRequired();
        user.Property(x => x.UserName).IsRequired();
        user.Property(x => x.NormalizedUserName).IsRequired();
        user.Property(x => x.LockoutEnd).HasConversion(
            value => value.HasValue ? value.Value.UtcDateTime : (DateTime?)null,
            value => value.HasValue ? new DateTimeOffset(value.Value, TimeSpan.Zero) : null)
            .HasColumnType("datetime(6)");
        user.HasIndex(x => x.NormalizedEmail).IsUnique().HasDatabaseName("uq_users_normalized_email");
        user.HasIndex(x => x.NormalizedUserName).HasDatabaseName("uq_users_normalized_user_name");

        var role = model.Entity<ApplicationRole>();
        role.ToTable("roles");
        role.Property(x => x.Description).HasMaxLength(500);
        role.HasIndex(x => x.NormalizedName).HasDatabaseName("uq_roles_normalized_name");
        model.Entity<IdentityUserRole<long>>().ToTable("user_roles");
        model.Entity<IdentityRoleClaim<long>>().ToTable("role_claims");
        model.Entity<IdentityUserClaim<long>>().ToTable("user_claims");
        ConfigureKeys(model);
    }

    private static void ConfigureKeys(ModelBuilder model)
    {
        var login = model.Entity<IdentityUserLogin<long>>();
        login.ToTable("user_logins");
        login.Property(x => x.LoginProvider).HasMaxLength(128);
        login.Property(x => x.ProviderKey).HasMaxLength(128);

        var token = model.Entity<IdentityUserToken<long>>();
        token.ToTable("user_tokens");
        token.Property(x => x.LoginProvider).HasMaxLength(128);
        token.Property(x => x.Name).HasMaxLength(128);
    }
}
