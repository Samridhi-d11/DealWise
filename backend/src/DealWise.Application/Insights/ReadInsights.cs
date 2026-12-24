namespace DealWise.Application.Insights;

// Each page goes to the first source that reads it, so no page is paid for twice.
public sealed class ReadInsights(IListingPages listings, IEnumerable<IInsightSource> sources, TimeProvider clock)
{
    private readonly IInsightSource[] _sources = sources.ToArray();

    public bool IsAvailable => _sources.Length > 0;

    public async Task<ProductInsights> ExecuteAsync(Guid variant, CancellationToken token)
    {
        var pages = await listings.ReadAsync(variant, token);
        var groups = pages.GroupBy(page => _sources.FirstOrDefault(s => s.Reads(page)));
        var found = await Task.WhenAll(groups.Where(g => g.Key is not null)
            .Select(g => g.Key!.ReadAsync(g.ToArray(), token)));
        var read = found.SelectMany(f => f).ToDictionary(f => f.Key, f => f.Value);
        return new ProductInsights(_sources.Any(s => s.IsSample), clock.GetUtcNow().UtcDateTime,
            pages.Select(page => Describe(page, read.GetValueOrDefault(page.Url))).ToArray());
    }

    private static StoreInsight Describe(ListingPage page, PageInsight? insight) =>
        new(page.Merchant, page.Url, insight is not null, insight?.Reviews, insight?.Offers ?? []);
}
