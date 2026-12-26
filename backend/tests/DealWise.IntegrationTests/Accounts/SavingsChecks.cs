using System.Net;
using System.Net.Http.Json;
using DealWise.Application.Cards;
using DealWise.Application.Memberships;
using DealWise.Application.Savings;
using DealWise.Application.Search;
using DealWise.Domain.Benefits;
using DealWise.Domain.Cards;
using DealWise.Domain.Memberships;
using DealWise.Domain.Products;
using DealWise.Domain.Savings;
using DealWise.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MySql.Data.MySqlClient;

namespace DealWise.IntegrationTests.Accounts;

internal static class SavingsChecks
{
    internal static async Task ImportAsync(DealWiseDbContext db)
    {
        using var stream = typeof(SavingsChecks).Assembly.GetManifestResourceStream("SampleOffers.sql")!;
        using var reader = new StreamReader(stream);
        var sql = await reader.ReadToEndAsync();
        var batch = sql[sql.IndexOf("START TRANSACTION;", StringComparison.Ordinal)..];
        for (var pass = 0; pass < 2; pass++) await db.Database.ExecuteSqlRawAsync(batch);
        Assert.Equal(3, await db.Set<Offer>().CountAsync());
        Assert.Equal(1, await db.Set<OfferPair>().CountAsync());
        Assert.Equal(1, await db.Set<VoucherOffer>().CountAsync());
    }

    // Runs after the other imports, twice, so a repeated import adds nothing.
    internal static async Task ImportCurrentAsync(DealWiseDbContext db)
    {
        using var stream = typeof(SavingsChecks).Assembly.GetManifestResourceStream("OnlineRewards.sql")!;
        using var reader = new StreamReader(stream);
        var sql = await reader.ReadToEndAsync();
        var batch = sql[sql.IndexOf("START TRANSACTION;", StringComparison.Ordinal)..];
        for (var pass = 0; pass < 2; pass++)
        {
            await db.Database.ExecuteSqlRawAsync(batch);
            Assert.Equal(12, await db.Set<CardProduct>().CountAsync());
            Assert.Equal(19, await db.Set<CardBenefit>().CountAsync());
            Assert.Equal(7, await db.Set<Offer>().CountAsync());
        }
        await ImportCardNamesAsync(db);
    }

    private static async Task ImportCardNamesAsync(DealWiseDbContext db)
    {
        var batch = await ScriptAsync("CardCatalog.sql");
        for (var pass = 0; pass < 2; pass++)
        {
            await db.Database.ExecuteSqlRawAsync(batch);
            Assert.Equal(402, await db.Set<CardProduct>().CountAsync());
        }
        var popular = await ScriptAsync("PopularRewards.sql");
        for (var pass = 0; pass < 2; pass++)
        {
            await db.Database.ExecuteSqlRawAsync(popular);
            Assert.Equal(403, await db.Set<CardProduct>().CountAsync());
            Assert.Equal(30, await db.Set<CardBenefit>().CountAsync());
        }
    }

    private static async Task<string> ScriptAsync(string name)
    {
        using var stream = typeof(SavingsChecks).Assembly.GetManifestResourceStream(name)!;
        using var reader = new StreamReader(stream);
        var sql = await reader.ReadToEndAsync();
        return sql[sql.IndexOf("START TRANSACTION;", StringComparison.Ordinal)..];
    }

    internal static async Task VerifyConstraintsAsync(DealWiseDbContext db)
    {
        var store = await db.Set<Merchant>().Select(m => m.Id).FirstAsync();
        var start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        Offer Row(string code, decimal value = 5, OfferKind kind = OfferKind.Coupon, DateTime? until = null,
            string source = "https://example.invalid") => new()
            {
                MerchantId = store, Code = code, Title = "Fixture", Kind = kind, ValidFrom = start, ValidUntil = until,
                Calculation = DiscountCalculation.Percentage, DiscountValue = value, SourceUrl = source
            };
        db.Add(Row("ONE"));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        await RejectAsync(db, Row("ONE"), 1062);
        await RejectAsync(db, Row("TWO", value: 101), 3819);
        await RejectAsync(db, Row("TWO", kind: OfferKind.BankInstant), 3819);
        await RejectAsync(db, Row("TWO", until: start), 3819);
        await RejectAsync(db, Row("TWO", source: "http://example.invalid"), 3819);
        await RejectAsync(db,
            new OfferProduct(await db.Set<Offer>().Select(o => o.Id).SingleAsync(), long.MaxValue, true), 1452);
    }

    internal static async Task VerifyApiAsync(WebApplicationFactory<Program> app, string jwt)
    {
        using var client = app.CreateClient();
        var route = "/api/v1/savings/" + Guid.NewGuid();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(route)).StatusCode);
        client.DefaultRequestHeaders.Authorization = new("Bearer", jwt);
        Assert.Empty((await client.GetFromJsonAsync<StoreSaving[]>(route))!);

        var found = await client.GetFromJsonAsync<SearchResult>(
            "/api/v1/search?q=aster%20n5%20mint%2012gb%20ram%20256gb");
        route = "/api/v1/savings/" + found!.VariantId;
        var guest = (await client.GetFromJsonAsync<StoreSaving[]>(route))!;
        Assert.Equal([42048m, 42499m, 42690m], guest.Select(s => s.Effective));
        Assert.Equal(["Flipkart", "Amazon", "Croma"], guest.Select(s => s.Merchant));

        await client.PostAsJsonAsync("/api/v1/cards", new CardInput("ICICI", "AMAZON_PAY", null, "Daily"));
        await client.PostAsJsonAsync("/api/v1/memberships", new AddMembership("AMAZON", "PRIME", null));
        var amazon = (await client.GetFromJsonAsync<StoreSaving[]>(route))![0];
        // 42,999 - 500 coupon - 1,500 bank offer = 40,999 today, then 5% Prime reward.
        Assert.Equal(("Amazon", 40999m, 2049.95m, 38949.05m, "ICICI Bank Amazon Pay (Daily)"),
            (amazon.Merchant, amazon.Payable, amazon.Later, amazon.Effective, amazon.Card));
        Assert.Equal(["Coupon", "Bank offer", "Card reward"], amazon.Steps.Select(s => s.Kind));

        Assert.Equal(new StoreMembership("Amazon Prime", true), Assert.Single(amazon.Memberships));
        Assert.Empty(guest.SelectMany(s => s.Memberships));

        await VerifyLiveModeAsync(app, found.VariantId!.Value);
        await client.DeleteAsync("/api/v1/memberships/AMAZON/PRIME");
        var cards = await client.GetFromJsonAsync<CardCatalog>("/api/v1/cards");
        await client.DeleteAsync("/api/v1/cards/" + cards!.Saved.Single().PublicId);
    }

    // Without the sample source the invented prices and offers must disappear, and old prices must not be used.
    private static async Task VerifyLiveModeAsync(WebApplicationFactory<Program> app, Guid variant)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DealWiseDbContext>();
        var live = new Infrastructure.Savings.SavingsReader(db, []);
        Assert.Empty(await live.PricesAsync([variant], DateTime.UtcNow.AddHours(-1), default));
        var sample = new Infrastructure.Savings.SavingsReader(db, [new Infrastructure.Search.SampleSource()]);
        var prices = await sample.PricesAsync([variant], DateTime.UtcNow.AddHours(-1), default);
        // Reliance Digital does not state its delivery charge. Its price is kept, but marked incomplete.
        Assert.Equal(4, prices.Length);
        Assert.Single(prices, p => !p.IsComplete);
        var order = new Order(prices[0].MerchantId, [new OrderLine(prices[0].ProductId, 42999)], 0);
        var book = await live.OffersAsync(prices.Select(p => p.MerchantId).ToArray(), DateTime.UtcNow, default);
        Assert.Empty(book.For(order, DateTime.UtcNow, new HashSet<long>()));
        Assert.Empty(await sample.PricesAsync([variant], DateTime.UtcNow.AddHours(1), default));
        Assert.True(await db.Set<PriceObservation>().AnyAsync());
    }

    private static async Task RejectAsync(DealWiseDbContext db, object row, int code)
    {
        db.Add(row);
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        Assert.Equal(code, Assert.IsType<MySqlException>(error.GetBaseException()).Number);
        db.ChangeTracker.Clear();
    }
}
