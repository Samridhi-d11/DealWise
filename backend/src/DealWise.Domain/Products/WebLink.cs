using System.Text.RegularExpressions;

namespace DealWise.Domain.Products;

// Finds a web address in pasted text. Store apps share a sentence around the link, and people leave out "https://".
public static partial class WebLink
{
    public static string? Find(string text)
    {
        if (Address().Match(text) is not { Success: true } match) return null;
        var link = match.Value.TrimEnd('.', ',', ';', ':', '!', '?', ')', ']', '}', '"', '\'', '>');
        return "https://" + Scheme().Replace(link, string.Empty);
    }

    [GeneratedRegex(@"\bhttps?://\S+|(?<![\w@.-])(?:www\.\S+|(?:[a-z0-9-]+\.)+(?:in|com)/\S+)",
        RegexOptions.IgnoreCase)]
    private static partial Regex Address();

    [GeneratedRegex("^https?://", RegexOptions.IgnoreCase)]
    private static partial Regex Scheme();
}
