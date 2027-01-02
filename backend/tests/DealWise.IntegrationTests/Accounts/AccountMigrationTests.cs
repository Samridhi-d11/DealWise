using DealWise.Domain.Accounts;
using DealWise.Infrastructure;
using DealWise.Infrastructure.Identity;
using DealWise.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using MySql.Data.MySqlClient;

namespace DealWise.IntegrationTests.Accounts;

public sealed class AccountMigrationTests
{
    [DisposableMySqlFact]
    public async Task Fresh_upgrade_rollback_and_reapply_preserve_account_constraints()
    {
        var connection = await DisposableMySql.VerifyAsync();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddInfrastructure().AddPersistence(options => options.UseMySQL(connection));
        await using var provider = services.BuildServiceProvider(validateScopes: true);
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DealWiseDbContext>();
        var migrator = db.GetService<IMigrator>();
        Assert.Empty(await db.Database.GetAppliedMigrationsAsync());

        await migrator.MigrateAsync("InitialIdentity");
        await VerifySchemaAsync(db, 1, 9);
        var user = await CreateCustomerAsync(scope.ServiceProvider);
        await SessionConstraintChecks.VerifyAsync(db, user.Id);
        await migrator.MigrateAsync("AddAddresses");
        await VerifySchemaAsync(db, 2, 11);
        Assert.Single(await db.Users.AsNoTracking().ToListAsync());
        await VerifyConstraintsAsync(db, user);

        await db.Database.ExecuteSqlRawAsync("INSERT INTO roles (name) VALUES ('GuardFixture')");
        var blocked = await Assert.ThrowsAsync<MySqlException>(() => migrator.MigrateAsync());
        Assert.Equal(1242, blocked.Number);
        await VerifySchemaAsync(db, 2, 11);
        Assert.Equal(1, await db.Database.ExecuteSqlRawAsync("DELETE FROM roles WHERE name = 'GuardFixture'"));
        await migrator.MigrateAsync("RemoveUnusedIdentityTables");
        await VerifySchemaAsync(db, 3, 5);
        Assert.Equal(3, await db.Set<UserAddress>().CountAsync());
        await VerifyStoreAsync(scope.ServiceProvider, user);
        await migrator.MigrateAsync("AddMyCards");
        await VerifySchemaAsync(db, 4, 10);
        await CardMigrationChecks.VerifyAsync(db, user.Id);
        await migrator.MigrateAsync("AddMemberships");
        await VerifySchemaAsync(db, 5, 13);
        Assert.Equal(8, await db.Set<DealWise.Domain.Memberships.MembershipPlan>().CountAsync());
        await migrator.MigrateAsync("AddProductListings");
        await VerifySchemaAsync(db, 7, 20);
        await migrator.MigrateAsync("AddOffers");
        await VerifySchemaAsync(db, 8, 24);
        // The model includes later columns, so constraints are checked on the latest schema.
        await migrator.MigrateAsync();
        await SavingsChecks.VerifyConstraintsAsync(db);
        await migrator.MigrateAsync("AddOffers");
        await migrator.MigrateAsync("AddShoppingLists");
        await VerifySchemaAsync(db, 9, 26);
        await migrator.MigrateAsync("AddWishlistAndHistory");
        await VerifySchemaAsync(db, 10, 28);
        await migrator.MigrateAsync("AddListingRatings");
        await VerifySchemaAsync(db, 11, 29);
        await ProductChecks.VerifyStorageAsync(scope.ServiceProvider);
        await migrator.MigrateAsync("AddProductListings");
        await VerifySchemaAsync(db, 7, 20);
        await migrator.MigrateAsync("AddCardBenefits");
        await VerifySchemaAsync(db, 6, 15);
        Assert.Equal(7, await db.Set<DealWise.Domain.Memberships.Merchant>().CountAsync());
        await BenefitChecks.VerifyConstraintsAsync(db);
        await migrator.MigrateAsync("AddMemberships");
        await VerifySchemaAsync(db, 5, 13);
        await migrator.MigrateAsync("AddMyCards");
        await VerifySchemaAsync(db, 4, 10);
        Assert.Equal(2, await db.Set<DealWise.Domain.Cards.UserCard>().CountAsync(c => c.UserId == user.Id));
        Assert.Equal(3, await db.Set<UserAddress>().CountAsync(a => a.UserId == user.Id));
        await migrator.MigrateAsync("RemoveUnusedIdentityTables");
        await VerifySchemaAsync(db, 3, 5);
        Assert.Equal(user.Id, await db.Users.Select(u => u.Id).SingleAsync());
        Assert.Equal(3, await db.Set<UserAddress>().CountAsync(a => a.UserId == user.Id));
        await migrator.MigrateAsync("AddMyCards");
        await VerifySchemaAsync(db, 4, 10);
        await CardMigrationChecks.VerifyAsync(db, user.Id);
        await migrator.MigrateAsync("AddAddresses");
        await VerifySchemaAsync(db, 2, 11);
        await migrator.MigrateAsync("InitialIdentity");
        await VerifySchemaAsync(db, 1, 9);
        Assert.Equal(user.Email, (await db.Users.AsNoTracking().SingleAsync()).Email);
        await migrator.MigrateAsync("0");
        await VerifySchemaAsync(db, 0, 0);
        await migrator.MigrateAsync();
        await VerifySchemaAsync(db, 13, 29);
        Assert.Empty(await db.Users.AsNoTracking().ToListAsync());
        await CardMigrationChecks.ImportAsync(db);
        await BenefitChecks.ImportAsync(db);
        await SavingsChecks.ImportAsync(db);
        await RegistrationChecks.VerifyAsync(connection);
        await SavingsChecks.ImportCurrentAsync(db);
    }

    private static async Task VerifyStoreAsync(IServiceProvider services, ApplicationUser original)
    {
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await users.FindByEmailAsync(original.Email!);
        Assert.NotNull(user);
        Assert.Equal(original.Id, user.Id);
        var password = Guid.NewGuid().ToString("N") + "Aa1!";
        Assert.True((await users.AddPasswordAsync(user, password)).Succeeded);
        services.GetRequiredService<DealWiseDbContext>().ChangeTracker.Clear();
        var saved = await users.FindByIdAsync(await users.GetUserIdAsync(user));
        Assert.NotNull(saved);
        Assert.True(await users.CheckPasswordAsync(saved, password));
        Assert.False(await users.CheckPasswordAsync(saved, Guid.NewGuid().ToString()));
    }

    private static async Task VerifySchemaAsync(DealWiseDbContext db, int migrations, int tables)
    {
        Assert.Equal(migrations, (await db.Database.GetAppliedMigrationsAsync()).Count());
        var count = await db.Database.SqlQueryRaw<long>(
            "SELECT COUNT(*) AS Value FROM information_schema.tables WHERE table_schema = DATABASE() " +
            "AND table_name <> '__EFMigrationsHistory' AND engine = 'InnoDB' AND table_collation LIKE 'utf8mb4%'")
            .SingleAsync();
        Assert.Equal(tables, count);
    }

    private static async Task<ApplicationUser> CreateCustomerAsync(IServiceProvider services)
    {
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        var customer = new ApplicationUser
        {
            FullName = "Test Customer", Email = "test@example.invalid",
            UserName = "test@example.invalid", PhoneNumber = "0000000000"
        };
        Assert.False(users.Options.SignIn.RequireConfirmedEmail);
        Assert.False(users.Options.SignIn.RequireConfirmedAccount);
        Assert.True((await users.CreateAsync(customer)).Succeeded);
        Assert.NotEqual(default, customer.CreatedAt);
        Assert.False(users.SupportsUserRole);
        Assert.False(users.SupportsUserLogin);
        Assert.False(users.SupportsUserClaim);
        return customer;
    }

    private static async Task VerifyConstraintsAsync(DealWiseDbContext db, ApplicationUser user)
    {
        var first = Address(user.Id, true);
        db.AddRange(first, Address(user.Id, false), Address(user.Id, false));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        var saved = await db.Set<UserAddress>().SingleAsync(a => a.IsDefault);
        Assert.Equal(first.PublicId, saved.PublicId);
        Assert.Equal(first.CreatedAt.AddTicks(-(first.CreatedAt.Ticks % 10)), saved.CreatedAt, TimeSpan.FromTicks(10));
        Assert.NotEqual(default, saved.CreatedAt);
        await RejectAsync(db, Address(user.Id, true), 1062);
        await RejectAsync(db, Address(user.Id, false, "012345"), 3819);
        await RejectAsync(db, Address(long.MaxValue, false), 1452);
        await RejectAsync(db, new ApplicationUser
        {
            FullName = "Duplicate", PhoneNumber = "0000000000", UserName = "second",
            NormalizedUserName = "SECOND", Email = user.Email, NormalizedEmail = user.NormalizedEmail
        }, 1062);
    }

    private static UserAddress Address(long userId, bool primary, string pin = "560001") =>
        new(userId, new AddressDetails(AddressType.Home, "Fixture", "Test City", "Test State", pin), primary);

    private static async Task RejectAsync(DealWiseDbContext db, object row, int code)
    {
        db.Add(row);
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        Assert.Equal(code, Assert.IsType<MySqlException>(error.GetBaseException()).Number);
        db.ChangeTracker.Clear();
    }
}
