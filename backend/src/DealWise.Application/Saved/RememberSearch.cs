using DealWise.Application.Search;
using DealWise.Domain.Saved;

namespace DealWise.Application.Saved;

public sealed class RememberSearch(IHistoryStore history)
{
    // Only searches that matched a product are kept, so mistyped or private text is not stored.
    public Task ExecuteAsync(long owner, string text, SearchResult result, CancellationToken token)
    {
        if (result.Offers.Length + result.Choices.Length == 0) return Task.CompletedTask;
        return SearchPhrase.ForHistory(text, result.Product, result.Variant) is { } phrase
            ? history.RecordAsync(owner, phrase, token) : Task.CompletedTask;
    }
}
