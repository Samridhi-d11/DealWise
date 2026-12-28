using System.Text.Json;

namespace DealWise.UnitTests.Cards;

public sealed class CatalogSnapshotTests
{
    private sealed record Observation(string IssuerCode, string ProductCode, string Name,
        string Type, string[] Networks, Uri Source, DateTimeOffset ObservedUtc, string MatchedText);

    [Fact]
    public void Ten_issuer_observations_are_distinct_and_name_their_source()
    {
        using var stream = typeof(CatalogSnapshotTests).Assembly
            .GetManifestResourceStream("Cards.catalog.json")!;
        var rows = JsonSerializer.Deserialize<Observation[]>(stream, JsonSerializerOptions.Web)!;
        Assert.Equal(10, rows.Length);
        Assert.Equal(10, rows.DistinctBy(row => (row.IssuerCode, row.ProductCode)).Count());
        Assert.Equal(10, rows.DistinctBy(row => row.Source).Count());
        Assert.Equal(5, rows.Count(row => row.Type == "Credit"));
        Assert.Equal(5, rows.Count(row => row.Type == "Debit"));

        foreach (var row in rows)
        {
            Assert.Equal("https", row.Source.Scheme);
            Assert.NotEqual(default, row.ObservedUtc);
            Assert.Contains(row.Name, row.MatchedText, StringComparison.OrdinalIgnoreCase);
        }
    }
}
