namespace DealWise.Application.Search;

public interface IProductSource
{
    string Code { get; }
    bool IsSample { get; }
    Task<FoundListing[]> SearchAsync(string query, IReadOnlyList<Store> stores, CancellationToken token);
}
