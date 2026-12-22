namespace DealWise.Application.Search;

// Optional second look at pages whose search result had no price or an unclear variant.
public interface IPriceDetails
{
    Task<IReadOnlyDictionary<string, StorePage>> ReadAsync(IReadOnlyList<string> urls, CancellationToken token);
}

// Price is null when the page has no clear selling price. Lines are the text above that price,
// because text below it often describes other products.
public sealed record StorePage(decimal? Price, IReadOnlyList<string> Lines, string Text);
