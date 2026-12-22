using DealWise.Domain.Accounts;
using DealWise.Domain.Benefits;
using DealWise.Domain.Cards;
using DealWise.Domain.Lists;
using DealWise.Domain.Memberships;
using DealWise.Domain.Products;
using DealWise.Domain.Saved;
using DealWise.Domain.Savings;
using DealWise.Infrastructure.Identity;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MySql.Data.MySqlClient;

namespace DealWise.Infrastructure;

public static class DevelopmentDatabase
{
    public static void AddDevelopmentDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var password = configuration["Database:Password"];
        if (string.IsNullOrWhiteSpace(password)) return;

        var connection = ParseLocalConnection(configuration.GetConnectionString("DealWise"));
        connection.Password = password;
        services.AddPersistence(options => options.UseMySQL(connection.ConnectionString));
    }

    private static MySqlConnectionStringBuilder ParseLocalConnection(string? value)
    {
        try
        {
            var connection = new MySqlConnectionStringBuilder(value ?? string.Empty);
            if (connection.Server == "127.0.0.1" && connection.Port == 3306 &&
                connection.Database == "dealwise_dev" && connection.UserID == "dealwise_app" &&
                string.IsNullOrEmpty(connection.Password))
                return connection;
        }
        catch (ArgumentException) { }
        catch (FormatException) { }

        throw new InvalidOperationException("Check ConnectionStrings:DealWise in appsettings.Development.json.");
    }

    public static async Task CheckDevelopmentDatabaseAsync(this IServiceProvider services)
    {
        var db = services.GetService<DealWiseDbContext>()
            ?? throw new InvalidOperationException("Set Database:Password in DealWise.Api User Secrets.");
        var applied = await db.Database.GetAppliedMigrationsAsync();
        if (!applied.SequenceEqual(db.Database.GetMigrations()))
            throw new InvalidOperationException("Local migration history differs from the application.");

        await db.Users.AnyAsync();
        await db.Set<UserAddress>().AnyAsync();
        await db.Set<PostalOffice>().AnyAsync();
        await db.Set<AuthenticationEvent>().AnyAsync();
        await db.Set<RefreshToken>().AnyAsync();
        await db.Set<Bank>().AnyAsync();
        await db.Set<CardNetwork>().AnyAsync();
        await db.Set<CardProduct>().AnyAsync();
        await db.Set<CardProductNetwork>().AnyAsync();
        await db.Set<UserCard>().AnyAsync();
        await db.Set<Merchant>().AnyAsync();
        await db.Set<MembershipPlan>().AnyAsync();
        await db.Set<UserMembership>().AnyAsync();
        await db.Set<RewardProgram>().AnyAsync();
        await db.Set<CardBenefit>().AnyAsync();
        await db.Set<MerchantDomain>().AnyAsync();
        await db.Set<Product>().AnyAsync();
        await db.Set<ProductVariant>().AnyAsync();
        await db.Set<MerchantListing>().AnyAsync();
        await db.Set<PriceObservation>().AnyAsync();
        await db.Set<Offer>().AnyAsync();
        await db.Set<OfferProduct>().AnyAsync();
        await db.Set<OfferPair>().AnyAsync();
        await db.Set<VoucherOffer>().AnyAsync();
        await db.Set<ShoppingList>().AnyAsync();
        await db.Set<ShoppingListItem>().AnyAsync();
        await db.Set<WishlistItem>().AnyAsync();
        await db.Set<SearchRecord>().AnyAsync();
        await db.Set<ListingRating>().AnyAsync();
        Console.WriteLine("Connected to dealwise_dev. Migration history matches and all 29 application tables are readable.");
    }
}
