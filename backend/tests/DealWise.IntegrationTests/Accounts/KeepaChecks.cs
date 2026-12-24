using DealWise.Domain.Products;
using DealWise.Infrastructure.Persistence;
using DealWise.Infrastructure.Search;
using Microsoft.EntityFrameworkCore;

namespace DealWise.IntegrationTests.Accounts;

internal static class KeepaChecks
{
    // Imported once, shown in place of invented history, and never used as a current price.
    internal static async Task VerifyStorageAsync(DealWiseDbContext db, Guid variant)
    {
        var handler = new KeepaStub("B0TEST0001");
        var import = new KeepaImport(db, handler.Prices(), new KeepaAsked());
        var reader = new PriceReader(db, [], new SampleHistorySettings(true), TimeProvider.System, import);
        var since = DateTime.UtcNow.AddDays(-30);
        for (var pass = 0; pass < 2; pass++)
        {
            var seen = await reader.ReadAsync(variant, since, default);
            Assert.NotEmpty(seen);
            Assert.DoesNotContain(seen, p => p.Sample);
        }
        Assert.Equal(1, handler.Calls);
        var saved = await db.Set<PriceObservation>().Where(o => o.Provider == KeepaPrices.Name).ToArrayAsync();
        Assert.InRange(saved.Length, 26, 30);
        Assert.All(saved, o => Assert.True(o.ObservedAt <= DateTime.UtcNow.AddDays(-2)));
        Assert.Equal(2, await db.Set<PriceObservation>().From(false).CountAsync());
    }
}
