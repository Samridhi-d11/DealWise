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

        await migrator.MigrateAsync("InitialIdentity");
        await VerifySchemaAsync(db, 1, 9);
        Assert.Equal(user.Email, (await db.Users.AsNoTracking().SingleAsync()).Email);
        await migrator.MigrateAsync("0");
        await VerifySchemaAsync(db, 0, 0);
        await migrator.MigrateAsync();
        await VerifySchemaAsync(db, 2, 11);
        Assert.Empty(await db.Users.AsNoTracking().ToListAsync());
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
        var roles = services.GetRequiredService<RoleManager<ApplicationRole>>();
        var customer = new ApplicationUser
        {
            FullName = "Test Customer", Email = "test@example.invalid",
            UserName = "test@example.invalid", PhoneNumber = "0000000000"
        };
        Assert.True(users.Options.SignIn.RequireConfirmedEmail);
        Assert.True((await roles.CreateAsync(new ApplicationRole { Name = "Customer" })).Succeeded);
        Assert.True((await users.CreateAsync(customer)).Succeeded);
        Assert.True((await users.AddToRoleAsync(customer, "Customer")).Succeeded);
        Assert.True(await users.IsInRoleAsync(customer, "Customer"));
        Assert.NotEqual(default, customer.CreatedAt);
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

    private static UserAddress Address(long userId, bool primary, string pin = "560001") => new()
    {
        UserId = userId, IsDefault = primary, AddressType = AddressType.Home,
        AddressLine1 = "Fixture", City = "Test City", State = "Test State", PostalCode = pin
    };

    private static async Task RejectAsync(DealWiseDbContext db, object row, int code)
    {
        db.Add(row);
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        Assert.Equal(code, Assert.IsType<MySqlException>(error.GetBaseException()).Number);
        db.ChangeTracker.Clear();
    }
}
