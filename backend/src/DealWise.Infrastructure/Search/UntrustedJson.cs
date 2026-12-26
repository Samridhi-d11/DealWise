using System.Text.Json;
using System.Text.RegularExpressions;

namespace DealWise.Infrastructure.Search;

// Reads provider responses that may miss any part or hold the wrong type.
internal static partial class UntrustedJson
{
    // Far above any product. A larger number is an error in the response.
    internal const decimal PriceLimit = 100_000_000;

    internal static JsonElement Child(JsonElement parent, string name) =>
        parent.ValueKind == JsonValueKind.Object && parent.TryGetProperty(name, out var value) ? value : default;

    internal static IEnumerable<JsonElement> Items(JsonElement parent, string name) =>
        Child(parent, name) is { ValueKind: JsonValueKind.Array } list ? list.EnumerateArray() : [];

    // Trimmed text without control characters. Null when nothing readable is left.
    internal static string? Text(JsonElement parent, string name)
    {
        var value = Child(parent, name);
        if (value.ValueKind != JsonValueKind.String) return null;
        var text = Whitespace().Replace(value.GetString()!, " ").Trim();
        return text.Length == 0 ? null : text;
    }

    internal static decimal? Rupees(JsonElement parent, string name)
    {
        var value = Child(parent, name);
        return value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out var amount)
            && amount is > 0 and < PriceLimit ? decimal.Round(amount, 2) : null;
    }

    [GeneratedRegex(@"[\p{C}\s]+")] private static partial Regex Whitespace();
}
