namespace DealWise.Application.Search;

// Suggests a clearer product name for a search that found nothing. Null means no suggestion.
public interface ISpellingHelper
{
    Task<string?> SuggestAsync(string text, CancellationToken token);
}
