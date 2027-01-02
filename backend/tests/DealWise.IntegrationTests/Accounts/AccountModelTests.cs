using DealWise.Domain.Accounts;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DealWise.IntegrationTests.Accounts;

public sealed class AccountModelTests
{
    [Fact]
    public void Model_and_checked_in_migrations_are_in_sync()
    {
        using var db = CreateContext();
        Assert.False(db.Database.HasPendingModelChanges());
        string[] tables =
        [
            "authentication_events", "banks", "card_benefits", "card_networks", "card_product_networks",
            "card_products", "listing_price_observations", "listing_ratings", "membership_plans",
            "merchant_domains", "merchant_listings", "merchants",
            "offer_products", "offer_stacking_rules", "offers", "postal_offices", "product_variants", "products",
            "refresh_tokens", "reward_programs",
            "search_history", "shopping_list_items", "shopping_lists", "user_addresses",
            "user_cards", "user_memberships", "users", "voucher_offers", "wishlist_items"
        ];
        Assert.Equal(tables, db.Model.GetEntityTypes().Select(entity => entity.GetTableName()).Order());
        Assert.Contains(db.Database.GetMigrations(), name =>
            name.EndsWith("_InitialIdentity", StringComparison.Ordinal));
        Assert.Contains(db.Database.GetMigrations(), name => name.EndsWith("_AddAddresses", StringComparison.Ordinal));
        Assert.Contains(db.Database.GetMigrations(), name => name.EndsWith("_AddMyCards", StringComparison.Ordinal));
    }

    [Fact]
    public void Address_uuid_uses_network_byte_order()
    {
        using var db = CreateContext();
        var field = db.Model.FindEntityType(typeof(UserAddress))!.FindProperty(nameof(UserAddress.PublicId))!;
        var converter = field.GetTypeMapping().Converter!;
        var uuid = Guid.Parse("00112233-4455-4677-8899-aabbccddeeff");
        var bytes = Assert.IsType<byte[]>(converter.ConvertToProvider(uuid));
        Assert.Equal("00112233445546778899AABBCCDDEEFF", Convert.ToHexString(bytes));
        Assert.Equal(uuid, converter.ConvertFromProvider(bytes));
    }

    private static DealWiseDbContext CreateContext() => new(
        new DbContextOptionsBuilder<DealWiseDbContext>()
            .UseMySQL("Server=model-only.invalid;Database=model_only")
            .Options);
}
