namespace DealWise.Application.Insights;

// Pages that could not be read are left out of the result.
public interface IInsightSource
{
    bool IsSample { get; }
    bool Reads(ListingPage page);
    Task<IReadOnlyDictionary<string, PageInsight>> ReadAsync(IReadOnlyList<ListingPage> pages, CancellationToken token);
}
