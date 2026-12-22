using System.Net;
using System.Net.Http.Json;
using DealWise.Application.Search;
using DealWise.Domain.Products;
using DealWise.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DealWise.IntegrationTests.Accounts;

internal static class ProductChecks
{
    private const string Route = "/api/v1/search?q=";

    internal static async Task VerifyStorageAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<DealWiseDbContext>();
        var catalog = services.GetRequiredService<IProductCatalog>();
        var stores = await catalog.StoresAsync(default);
        Assert.Equal(9, stores.Length);
        var link = StoreLink.Read("https://www.amazon.in/Aster-N5/dp/B0TEST0001?tag=private", stores)!;
        var listing = new FoundListing(link, "Aster N5 Mint 256 GB", 100.5m, null, Availability.Unknown);
        var time = new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc);
        var text = ProductText.Parse(listing.Title);

        var id = await catalog.RecordAsync(text, text.Attributes, [listing], "TEST", time, default);
        var again = await catalog.RecordAsync(ProductText.Parse("N5 Aster 256gb mint"), text.Attributes,
            [listing with { Price = 90 }], "TEST", time.AddDays(1), default);
        Assert.Equal(id, again);
        Assert.Equal(1, await db.Set<Product>().CountAsync());
        Assert.Equal("https://www.amazon.in/Aster-N5/dp/B0TEST0001",
            (await db.Set<MerchantListing>().AsNoTracking().SingleAsync()).ProductUrl);
        Assert.Equal([100.5m, 90m], await db.Set<PriceObservation>().OrderBy(p => p.ObservedAt)
            .Select(p => p.ListedPrice).ToArrayAsync());

        // The same page later shows another variant. Its price must not enter the first variant's history.
        var other = ProductText.Parse("Aster N5 Mint 128 GB");
        await catalog.RecordAsync(other, other.Attributes, [listing with { Price = 50 }], "TEST", time.AddDays(2), default);
        Assert.Equal(2, await db.Set<PriceObservation>().CountAsync());
        db.ChangeTracker.Clear();
    }

    internal static async Task VerifyApiAsync(WebApplicationFactory<Program> app, string jwt)
    {
        using var client = app.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(Route + "aster")).StatusCode);
        client.DefaultRequestHeaders.Authorization = new("Bearer", jwt);
        foreach (var bad in new[] { "", "ab", "256gb%20mint", "https%3A%2F%2Fexample.com%2Faster-n5%2Fp%2F1" })
            Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync(Route + bad)).StatusCode);

        var choice = await FindAsync(client, "aster n5 mint 12gb ram");
        Assert.Equal(["Mint · 12 GB RAM · 128 GB", "Mint · 12 GB RAM · 256 GB"], choice.Choices.Select(c => c.Label));
        Assert.Empty(choice.Offers);
        var result = await FindAsync(client, choice.Choices[1].Query);
        Assert.True(result.IsSample);
        Assert.Equal("Mint · 12 GB RAM · 256 GB", result.Variant);
        Assert.True(result.HasWinner);
        Assert.NotNull(result.VariantId);
        var ranked = result.Offers.Where(o => o.Rank is not null).ToArray();
        Assert.Equal(["FLIPKART", "AMAZON", "CROMA"], ranked.Select(o => o.MerchantCode));
        Assert.Equal([42048m, 42999m, 43490m], ranked.Select(o => o.Total!.Value));
        Assert.Null(result.Offers.Single(o => o.MerchantCode == "RELIANCE_DIGITAL").Total);
        Assert.Null(result.Offers.Single(o => o.MerchantCode == "VIJAY_SALES").Rank);
        Assert.False(result.Offers.Single(o => o.MerchantCode == "TATA_CLIQ").ExactVariant);
        Assert.DoesNotContain(result.Offers, o => o.Title.Contains("Pro") || o.Title.Contains("Cover"));

        var nothing = await FindAsync(client, "unlisted gadget");
        Assert.Empty(nothing.Offers);
        Assert.Null(nothing.VariantId);
    }

    private static async Task<SearchResult> FindAsync(HttpClient client, string query) =>
        (await client.GetFromJsonAsync<SearchResult>(Route + Uri.EscapeDataString(query)))!;
}
