using System.Text.Json;
using DealWise.Domain.Cards;

namespace DealWise.UnitTests.Cards;

public sealed class CatalogSnapshotTests
{
    private sealed record Observation(string IssuerCode, string ProductCode, string Name,
        string Type, string[] Networks, Uri Source, DateTimeOffset ObservedUtc, string MatchedText);

    [Fact]
    public void Ten_issuer_observations_resolve_without_inventing_networks()
    {
        using var stream = typeof(CatalogSnapshotTests).Assembly
            .GetManifestResourceStream("Cards.catalog.json")!;
        var rows = JsonSerializer.Deserialize<Observation[]>(stream, JsonSerializerOptions.Web)!;
        Assert.Equal(10, rows.Length);
        Assert.Equal(10, rows.DistinctBy(row => (row.IssuerCode, row.ProductCode)).Count());
        Assert.Equal(10, rows.DistinctBy(row => row.Source).Count());
        Assert.Equal(5, rows.Count(row => row.Type == "Credit"));
        Assert.Equal(5, rows.Count(row => row.Type == "Debit"));
        var catalog = rows.Select(row => new CardVariant(row.IssuerCode, row.ProductCode,
            Enum.Parse<CardType>(row.Type), [row.Name, row.MatchedText], row.Networks)).ToArray();

        foreach (var row in rows)
        {
            Assert.Equal("https", row.Source.Scheme);
            Assert.NotEqual(default, row.ObservedUtc);
            Assert.Contains(row.Name, row.MatchedText, StringComparison.OrdinalIgnoreCase);
            var match = CardVariant.Resolve(catalog, row.IssuerCode,
                Enum.Parse<CardType>(row.Type), row.Name);
            Assert.NotNull(match);
            Assert.Equal(row.ProductCode, match.ProductCode);
            Assert.All(row.Networks, network => Assert.True(match.SupportsNetwork(network)));
            Assert.False(match.SupportsNetwork(null));
        }
    }
}
