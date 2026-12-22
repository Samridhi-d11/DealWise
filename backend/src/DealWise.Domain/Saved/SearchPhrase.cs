using System.Text.RegularExpressions;

namespace DealWise.Domain.Saved;

// Decides what may be kept from a search. Links carry tracking data, so the product name replaces them.
public static partial class SearchPhrase
{
    public const int MaximumLength = 200;

    public static string? ForHistory(string input, string product, string variant)
    {
        var text = input.Contains("://", StringComparison.Ordinal) || input.Contains("www.", StringComparison.OrdinalIgnoreCase)
            ? $"{product} {variant.Replace(" · ", " ", StringComparison.Ordinal)}" : input;
        text = Spaces().Replace(text, " ").Trim().ToLowerInvariant();
        return text.Length is 0 or > MaximumLength || Personal().IsMatch(text) ? null : text;
    }

    // Email addresses and runs of ten or more digits, such as phone and card numbers.
    [GeneratedRegex(@"@|(?:\d[ -]?){10,}")]
    private static partial Regex Personal();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Spaces();
}
