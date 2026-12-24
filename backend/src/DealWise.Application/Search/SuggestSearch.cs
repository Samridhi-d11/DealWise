using System.Text.RegularExpressions;
using DealWise.Domain.Products;
using DealWise.Domain.Saved;

namespace DealWise.Application.Search;

// Offers a corrected search. The shopper decides whether to run it, because each search costs credits.
public sealed partial class SuggestSearch(IEnumerable<ISpellingHelper> helpers)
{
    private const int LongestSuggestion = 100;

    public async Task<string?> ExecuteAsync(string input, CancellationToken token)
    {
        // Links and anything that looks personal never leave DealWise.
        if (helpers.FirstOrDefault() is not { } helper || input.Contains("://", StringComparison.Ordinal)
            || SearchPhrase.ForHistory(input, string.Empty, string.Empty) is not { } text) return null;
        var suggestion = (await helper.SuggestAsync(text, token))?.Trim();
        return suggestion is { Length: >= 3 and <= LongestSuggestion } && Name().IsMatch(suggestion)
            && !suggestion.Equals(text, StringComparison.OrdinalIgnoreCase)
            && ProductText.Parse(suggestion).IsUsable ? suggestion : null;
    }

    [GeneratedRegex(@"^[\p{L}\p{M}\p{N} .+&'()-]+$")] private static partial Regex Name();
}
