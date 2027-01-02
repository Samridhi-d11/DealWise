namespace DealWise.Application.Insights;

// Readable text of store pages. Pages that could not be opened are left out.
public interface IPageText
{
    Task<IReadOnlyDictionary<string, string>> TextAsync(IReadOnlyList<string> urls, CancellationToken token);
}
