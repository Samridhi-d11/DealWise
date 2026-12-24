namespace DealWise.Application.Insights;

// Store pages already matched to this exact variant, one per store.
public interface IListingPages
{
    Task<ListingPage[]> ReadAsync(Guid variant, CancellationToken token);
}
