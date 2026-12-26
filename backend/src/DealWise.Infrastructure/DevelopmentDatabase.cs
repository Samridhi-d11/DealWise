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
        catch (Exception error) when (error is ArgumentException or FormatException)
        {
            // The parser's message can repeat the connection string, so report only where to look.
        }

        throw new InvalidOperationException("Check ConnectionStrings:DealWise in appsettings.Development.json.");
    }

    public static async Task CheckDevelopmentDatabaseAsync(this IServiceProvider services)
    {
        var db = services.GetService<DealWiseDbContext>()
            ?? throw new InvalidOperationException("Set Database:Password in DealWise.Api User Secrets.");
        var applied = await db.Database.GetAppliedMigrationsAsync();
        if (!applied.SequenceEqual(db.Database.GetMigrations()))
            throw new InvalidOperationException("Local migration history differs from the application.");

        var tables = Tables(db);
        foreach (var table in tables) await table.AnyAsync();
        Console.WriteLine("Connected to dealwise_dev. Migration history matches and all "
            + $"{tables.Length} application tables are readable.");
    }

    private static IQueryable<object>[] Tables(DealWiseDbContext db) =>
    [
        db.Users,
        db.Set<UserAddress>(),
        db.Set<PostalOffice>(),
        db.Set<AuthenticationEvent>(),
        db.Set<RefreshToken>(),
        db.Set<Bank>(),
        db.Set<CardNetwork>(),
        db.Set<CardProduct>(),
        db.Set<CardProductNetwork>(),
        db.Set<UserCard>(),
        db.Set<Merchant>(),
        db.Set<MembershipPlan>(),
        db.Set<UserMembership>(),
        db.Set<RewardProgram>(),
        db.Set<CardBenefit>(),
        db.Set<MerchantDomain>(),
        db.Set<Product>(),
        db.Set<ProductVariant>(),
        db.Set<MerchantListing>(),
        db.Set<PriceObservation>(),
        db.Set<Offer>(),
        db.Set<OfferProduct>(),
        db.Set<OfferPair>(),
        db.Set<VoucherOffer>(),
        db.Set<ShoppingList>(),
        db.Set<ShoppingListItem>(),
        db.Set<WishlistItem>(),
        db.Set<SearchRecord>(),
        db.Set<ListingRating>(),
    ];
}
