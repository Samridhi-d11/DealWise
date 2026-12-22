using DealWise.Domain.Cards;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace DealWise.IntegrationTests.Accounts;

internal static class CardMigrationChecks
{
    internal static async Task ImportAsync(DealWiseDbContext db)
    {
        using var stream = typeof(CardMigrationChecks).Assembly.GetManifestResourceStream("InitialCards.sql")!;
        using var reader = new StreamReader(stream);
        var sql = await reader.ReadToEndAsync();
        // The isolated runner has already verified the randomly named shared-memory instance.
        var batch = sql[sql.IndexOf("START TRANSACTION;", StringComparison.Ordinal)..];
        for (var pass = 0; pass < 2; pass++)
        {
            await db.Database.ExecuteSqlRawAsync(batch);
            Assert.Equal(5, await db.Set<Bank>().CountAsync());
            Assert.Equal(3, await db.Set<CardNetwork>().CountAsync());
            Assert.Equal(5, await db.Set<CardProductNetwork>().CountAsync());
            Assert.Equal(5, await db.Set<CardProduct>().CountAsync(p => p.CardType == CardType.Credit));
            Assert.Equal(5, await db.Set<CardProduct>().CountAsync(p => p.CardType == CardType.Debit));
            Assert.False(await db.Set<UserCard>().AnyAsync());
        }
    }

    internal static async Task VerifyAsync(DealWiseDbContext db, long owner)
    {
        db.ChangeTracker.Clear();
        Assert.Empty(await db.Set<UserCard>().ToListAsync());
        var issuer = new Bank("TEST", "Sample issuer", null);
        var network = new CardNetwork("A", "First");
        var other = new CardNetwork("B", "Second");
        db.AddRange(issuer, network, other);
        await db.SaveChangesAsync();

        CardProduct Product(string code, CardType type) =>
            new(issuer.Id, code, "Sample", type, "https://example.invalid/card", DateTime.UtcNow);
        var product = Product("ONE", CardType.Credit);
        var debit = Product("TWO", CardType.Debit);
        db.AddRange(product, debit);
        await db.SaveChangesAsync();
        db.AddRange(new CardProductNetwork(product.Id, network.Id),
            new CardProductNetwork(debit.Id, other.Id));
        await db.SaveChangesAsync();

        UserCard Selection(long? id) => new(owner, product.Id, id, null);
        var known = Selection(network.Id);
        db.AddRange(known, Selection(null));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        var saved = await db.Set<UserCard>().SingleAsync(x => x.PublicId == known.PublicId);
        Assert.Equal(network.Id, saved.CardNetworkId);
        Assert.NotEqual(default, saved.CreatedAt);
        Assert.True(saved.IsActive);
        Assert.Equal(2, await db.Set<UserCard>().CountAsync());

        await RejectAsync(db, Selection(null), 1062);
        await RejectAsync(db, Selection(network.Id), 1062);
        await RejectAsync(db, Selection(other.Id), 1452);
        await RejectAsync(db, new UserCard(long.MaxValue, product.Id, null, null), 1452);
        await RejectAsync(db, new UserCard(owner, long.MaxValue, null, null), 1452);
        await RejectAsync(db, Product("ONE", CardType.Debit), 1062);
        await RejectAsync(db, Product("BAD", (CardType)99), 3819);
        await RejectAsync(db, new CardProductNetwork(product.Id, network.Id), 1062);
        await RejectAsync(db, new CardNetwork("A", "Duplicate"), 1062);
        await RejectAsync(db, new Bank("TEST", "Duplicate", null), 1062);
    }

    private static async Task RejectAsync(DealWiseDbContext db, object row, int code)
    {
        db.Add(row);
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        Assert.Equal(code, Assert.IsType<MySqlException>(error.GetBaseException()).Number);
        db.ChangeTracker.Clear();
    }
}
