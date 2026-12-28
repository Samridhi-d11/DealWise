using System.Net;
using System.Net.Http.Json;
using DealWise.Application.Insights;
using DealWise.Application.Search;
using DealWise.Domain.Products;
using DealWise.Infrastructure.Persistence;
using DealWise.Infrastructure.Search;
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
        var listing = new FoundListing(link, "Aster N5 Mint 256 GB", 100.5m, null, Availability.Unknown,
            new FoundRating(4.1m, 12));
        var time = new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc);
        var text = ProductText.Parse(listing.Title);

        var id = await catalog.RecordAsync(text, text.Attributes, new([listing], "TEST", time), default);
        var again = await catalog.RecordAsync(ProductText.Parse("N5 Aster 256gb mint"), text.Attributes,
            new([listing with { Price = 90, Rating = new FoundRating(4.3m, 15) }], "TEST", time.AddDays(1)), default);
        Assert.Equal(id, again);
        Assert.Equal(1, await db.Set<Product>().CountAsync());
        Assert.Equal("https://www.amazon.in/Aster-N5/dp/B0TEST0001",
            (await db.Set<MerchantListing>().AsNoTracking().SingleAsync()).ProductUrl);
        Assert.Equal([100.5m, 90m], await db.Set<PriceObservation>().OrderBy(p => p.ObservedAt)
            .Select(p => p.ListedPrice).ToArrayAsync());

        var rating = await db.Set<ListingRating>().AsNoTracking().SingleAsync();
        Assert.Equal((4.3m, 15), (rating.Value, rating.Count));

        // The same page later shows another variant. Its price must not enter the first variant's history.
        var other = ProductText.Parse("Aster N5 Mint 128 GB");
        await catalog.RecordAsync(other, other.Attributes, new([listing with { Price = 50 }], "TEST", time.AddDays(2)),
            default);
        Assert.Equal(2, await db.Set<PriceObservation>().CountAsync());
        await VerifySampleHistoryAsync(db, id);
        await KeepaChecks.VerifyStorageAsync(db, id);
        await VerifyRewordedAsync(db, catalog, id, new([listing with { Price = 95 }], "TEST", time.AddDays(1.5)));
        db.ChangeTracker.Clear();
    }

    // Extra words name the same store page, so its price joins the saved variant instead of being dropped.
    private static async Task VerifyRewordedAsync(DealWiseDbContext db, IProductCatalog catalog, Guid saved,
        PriceSnapshot snapshot)
    {
        var reworded = ProductText.Parse("Aster N5 Handset Mint 256 GB");
        var before = await db.Set<PriceObservation>().CountAsync();
        Assert.Null(await catalog.FindAsync(reworded, reworded.Attributes, default));
        Assert.Equal(saved, await catalog.RecordAsync(reworded, reworded.Attributes, snapshot, default));
        Assert.Equal(before + 1, await db.Set<PriceObservation>().CountAsync());
        Assert.Null(await catalog.FindAsync(reworded, reworded.Attributes, default));
        var original = ProductText.Parse("Aster N5 Mint 256 GB");
        Assert.Equal(saved, await catalog.FindAsync(original, original.Attributes, default));
    }

    // Invented history is added once, is marked, and stays out of every other price query.
    private static async Task VerifySampleHistoryAsync(DealWiseDbContext db, Guid variant)
    {
        var reader = new PriceReader(db, [], new SampleHistorySettings(true), TimeProvider.System);
        for (var pass = 0; pass < 2; pass++)
        {
            var seen = await reader.ReadAsync(variant, DateTime.UtcNow.AddYears(-1), default);
            Assert.Equal(60, seen.Count(p => p.Sample));
        }
        Assert.Equal(62, await db.Set<PriceObservation>().CountAsync());
        Assert.Equal(2, await db.Set<PriceObservation>().From(false).CountAsync());
        var real = await new PriceReader(db, [], new SampleHistorySettings(false), TimeProvider.System)
            .ReadAsync(variant, DateTime.UtcNow.AddYears(-1), default);
        Assert.DoesNotContain(real, p => p.Sample);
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

        Assert.Equal((4.4m, 5210), (ranked[0].Rating, ranked[0].RatingCount));

        await VerifyInsightsAsync(client, result.VariantId.Value);
        var nothing = await FindAsync(client, "unlisted gadget");
        Assert.Empty(nothing.Offers);
        Assert.Null(nothing.VariantId);
    }

    private static async Task VerifyInsightsAsync(HttpClient client, Guid phone)
    {
        var insights = (await client.GetFromJsonAsync<ProductInsights>($"/api/v1/products/{phone}/insights"))!;
        Assert.True(insights.IsSample);
        var amazon = insights.Stores.Single(s => s.Merchant == "Amazon");
        Assert.Equal([Sentiment.Positive, Sentiment.Negative], amazon.Reviews!.Topics.Select(t => t.Sentiment));
        Assert.Equal(("SAMPLE250", 250m), (amazon.Offers[0].Code, amazon.Offers[0].Saving));
        Assert.False(insights.Stores.Single(s => s.Merchant == "Croma").WasRead);
        // Its variant isn't confirmed, so it is never saved, but the shopper sees it in the comparison.
        Assert.False(insights.Stores.Single(s => s.Merchant == "Tata CLiQ").ExactVariant);
        Assert.True(amazon.ExactVariant);
        var unknown = await client.GetFromJsonAsync<ProductInsights>($"/api/v1/products/{Guid.NewGuid()}/insights");
        Assert.Empty(unknown!.Stores);
    }

    // Later checks reuse the searched phone, so the whole run stays inside the real search limit.
    internal static async Task<Guid> PhoneAsync(IServiceProvider services) =>
        await services.GetRequiredService<DealWiseDbContext>().Set<ProductVariant>()
            .Where(v => v.Label == "Mint · 12 GB RAM · 256 GB").OrderBy(v => v.Id).Select(v => v.PublicId).FirstAsync();

    private static async Task<SearchResult> FindAsync(HttpClient client, string query) =>
        (await client.GetFromJsonAsync<SearchResult>(Route + Uri.EscapeDataString(query)))!;
}
