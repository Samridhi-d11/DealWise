namespace DealWise.Application.Search;

// Optional second look at listings whose search result had no price.
public interface IPriceDetails
{
    Task<IReadOnlyDictionary<string, decimal>> ReadAsync(IReadOnlyList<string> urls, CancellationToken token);
}
