namespace DealWise.Application.Search;

// Optional prices that name a store but not its page, so they need other evidence before use.
public interface IStoreQuotes
{
    Task<StoreQuote[]> ReadAsync(string query, IReadOnlyList<Store> stores, CancellationToken token);
}

public sealed record StoreQuote(long StoreId, string Title, decimal Price);
