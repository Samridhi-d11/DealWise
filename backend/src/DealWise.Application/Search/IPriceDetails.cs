namespace DealWise.Application.Search;

// Optional second look at pages whose search result had no price or an unclear variant.
public interface IPriceDetails
{
    Task<IReadOnlyDictionary<string, StorePage>> ReadAsync(IReadOnlyList<string> urls, CancellationToken token);
}

// Lines are the page text above the price. Text below it often describes other products.
public sealed record StorePage(decimal Price, IReadOnlyList<string> Lines);
