using System.Text.RegularExpressions;

namespace DealWise.Domain.Accounts;

public static partial class AddressNormalizer
{
    [GeneratedRegex(@"\s+")]
    private static partial Regex Spaces();

    public static string? Label(string? text) =>
        string.IsNullOrWhiteSpace(text) ? null : Spaces().Replace(text.Trim(), " ");

    private static string Key(string value) =>
        Label(value.Replace(',', ' '))?.ToUpperInvariant() ?? "";

    private static string Lines(UserAddress a) =>
        Key(string.Join(" ", a.AddressLine1, a.AddressLine2, a.AddressLine3, a.AddressLine4));

    public static bool SameLocation(UserAddress a, UserAddress b) =>
        a.PostalCode == b.PostalCode && Key(a.City) == Key(b.City) &&
        Key(a.State) == Key(b.State) && Lines(a) == Lines(b);
}
