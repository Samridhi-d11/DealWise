using System.Net;
using System.Net.Http.Json;
using DealWise.Application.Benefits;
using DealWise.Application.Cards;
using DealWise.Application.Memberships;
using DealWise.Application.Merchants;
using DealWise.Domain.Benefits;
using DealWise.Domain.Cards;
using DealWise.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace DealWise.IntegrationTests.Accounts;

internal static class BenefitChecks
{
    private const string Route = "/api/v1/benefits?merchant=AMAZON&amount=10000";

    internal static async Task ImportAsync(DealWiseDbContext db)
    {
        using var stream = typeof(BenefitChecks).Assembly.GetManifestResourceStream("CardBenefits.sql")!;
        using var reader = new StreamReader(stream);
        var sql = await reader.ReadToEndAsync();
        var batch = sql[sql.IndexOf("START TRANSACTION;", StringComparison.Ordinal)..];
        for (var pass = 0; pass < 2; pass++)
        {
            await db.Database.ExecuteSqlRawAsync(batch);
            Assert.Equal(9, await db.Set<CardBenefit>().CountAsync());
            Assert.Equal(5, await db.Set<CardBenefit>().CountAsync(b => b.VerifiedAt != null));
            Assert.Equal(1, await db.Set<RewardProgram>().CountAsync());
        }
    }

    internal static async Task VerifyConstraintsAsync(DealWiseDbContext db)
    {
        var card = await db.Set<CardProduct>().Select(p => p.Id).FirstAsync();
        var start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        CardBenefit Rate(decimal value, DateTime? until = null, decimal? cap = null, long? product = null,
            BenefitCalculation kind = BenefitCalculation.Percentage) => new()
        {
            CardProductId = product ?? card, BenefitCode = "BASE", BenefitValue = value, ValidFrom = start,
            Calculation = kind, ValidUntil = until, MaximumBenefit = cap,
            SourceUrl = "https://example.invalid/terms"
        };
        db.Add(Rate(5));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        await RejectAsync(db, Rate(4), 1062);
        await RejectAsync(db, Rate(101), 3819);
        await RejectAsync(db, Rate(5, until: start), 3819);
        await RejectAsync(db, Rate(5, cap: 100), 3819);
        await RejectAsync(db, Rate(5, kind: BenefitCalculation.PointsPerSpendUnit), 3819);
        await RejectAsync(db, Rate(5, product: long.MaxValue), 1452);
    }

    internal static async Task VerifyApiAsync(WebApplicationFactory<Program> app, string jwt)
    {
        using var client = app.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(Route)).StatusCode);
        client.DefaultRequestHeaders.Authorization = new("Bearer", jwt);
        Assert.Equal(12, (await client.GetFromJsonAsync<MerchantOption[]>("/api/v1/merchants"))!.Length);
        Assert.Empty((await ReadAsync(client))!);
        foreach (var bad in new[] { "merchant=UNKNOWN&amount=10", "merchant=AMAZON&amount=0", "merchant=AMAZON" })
            Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync("/api/v1/benefits?" + bad)).StatusCode);

        await client.PostAsJsonAsync("/api/v1/cards", new CardInput("ICICI", "AMAZON_PAY", null, null));
        await client.PostAsJsonAsync("/api/v1/cards", new CardInput("HDFC", "MILLENNIA_CREDIT", null, null));
        var cards = await ReadAsync(client);
        Assert.Equal(300m, cards[0].Estimate!.Value);
        Assert.Equal(500m, cards[0].WithMembership!.Value);
        Assert.Equal("Amazon Prime", cards[0].WithMembership!.Membership);
        Assert.Equal(nameof(BenefitStatus.NoVerifiedRate), cards[1].Status);

        const string plans = "/api/v1/memberships";
        await client.PostAsJsonAsync(plans, new AddMembership("AMAZON", "PRIME", null));
        cards = await ReadAsync(client);
        Assert.Equal(500m, cards[0].Estimate!.Value);
        Assert.Null(cards[0].WithMembership);
        await client.PutAsJsonAsync(plans + "/AMAZON/PRIME", new UpdateMembership(new DateOnly(2020, 1, 1)));
        Assert.Equal(300m, (await ReadAsync(client))[0].Estimate!.Value);

        var flipkart = await ReadAsync(client, "FLIPKART", 10000);
        Assert.Equal(100m, flipkart.Single(c => c.Name == cards[0].Name).Estimate!.Value);

        await client.PostAsJsonAsync("/api/v1/cards", new CardInput("SBI_CARD", "CASHBACK", null, null));
        cards = await ReadAsync(client, "AMAZON", 50000);
        var capped = cards.Single(c => c.Issuer == "SBI Card").Estimate!;
        Assert.Equal(2000m, capped.Value);
        Assert.True(capped.Capped);

        // Leave the account as the following checks expect it.
        await client.DeleteAsync(plans + "/AMAZON/PRIME");
        foreach (var card in cards) await client.DeleteAsync("/api/v1/cards/" + card.PublicId);
    }

    private static async Task<CardEstimate[]> ReadAsync(HttpClient client) =>
        (await client.GetFromJsonAsync<CardEstimate[]>(Route))!;

    private static async Task<CardEstimate[]> ReadAsync(HttpClient client, string merchant, int amount) =>
        (await client.GetFromJsonAsync<CardEstimate[]>($"/api/v1/benefits?merchant={merchant}&amount={amount}"))!;

    private static async Task RejectAsync(DealWiseDbContext db, CardBenefit row, int code)
    {
        db.Add(row);
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        Assert.Equal(code, Assert.IsType<MySqlException>(error.GetBaseException()).Number);
        db.ChangeTracker.Clear();
    }
}
