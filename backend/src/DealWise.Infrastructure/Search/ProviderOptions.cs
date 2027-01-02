using System.Text.RegularExpressions;

namespace DealWise.Infrastructure.Search;

public sealed partial class ProviderOptions
{
    public bool Enabled { get; init; }
    public string ApiKey { get; init; } = string.Empty;
    public int TimeoutSeconds { get; init; } = 8;

    // Only AI providers use a model.
    public string Model { get; init; } = "gemini-3.5-flash-lite";

    public bool IsValid => !Enabled || (!string.IsNullOrWhiteSpace(ApiKey) && TimeoutSeconds is > 0 and <= 20
        && ModelName().IsMatch(Model));

    [GeneratedRegex("^[a-z0-9.-]+$")] private static partial Regex ModelName();
}
