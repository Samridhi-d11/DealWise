using DealWise.Application.Insights;

namespace DealWise.Infrastructure.Insights;

// Any store page, read as text and then by the AI. C# keeps only what the page itself proves.
public sealed class PageInsights(IPageText pages, IPageAnalyst analyst) : IInsightSource
{
    public bool IsSample => false;

    public bool Reads(ListingPage page) => true;

    public async Task<IReadOnlyDictionary<string, PageInsight>> ReadAsync(
        IReadOnlyList<ListingPage> listings, CancellationToken token)
    {
        var texts = await pages.TextAsync(listings.Select(l => l.Url).ToArray(), token);
        var read = await Task.WhenAll(texts.Where(t => !string.IsNullOrWhiteSpace(t.Value))
            .Select(async t => (t.Key, Insight: await CheckAsync(t.Value, token))));
        return read.Where(r => r.Insight is not null).ToDictionary(r => r.Key, r => r.Insight!);
    }

    private async Task<PageInsight?> CheckAsync(string text, CancellationToken token) =>
        await analyst.ReadAsync(text, token) is { } claims ? PageEvidence.Check(text, claims) : null;
}
