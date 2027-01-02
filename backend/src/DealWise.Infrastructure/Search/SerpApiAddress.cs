namespace DealWise.Infrastructure.Search;

internal static class SerpApiAddress
{
    // The address holds the key, so it must never be logged.
    internal static string Search(string apiKey, params (string Name, string Value)[] parameters) =>
        "search.json?" + string.Join('&',
            parameters.Append((Name: "api_key", Value: apiKey))
                .Select(p => $"{p.Name}={Uri.EscapeDataString(p.Value)}"));
}
