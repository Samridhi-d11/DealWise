namespace DealWise.Application.Insights;

// Store pages shown or saved for this variant, one per store.
public interface IListingPages
{
    Task<ListingPage[]> ReadAsync(Guid variant, CancellationToken token);
}
