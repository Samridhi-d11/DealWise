namespace DealWise.Infrastructure.Search;

public sealed class ProviderOptions
{
    public bool Enabled { get; init; }
    public string ApiKey { get; init; } = string.Empty;
    public int TimeoutSeconds { get; init; } = 8;

    public bool IsValid => !Enabled || (!string.IsNullOrWhiteSpace(ApiKey) && TimeoutSeconds is > 0 and <= 20);
}
