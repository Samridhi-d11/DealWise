namespace DealWise.Infrastructure.PostalCodes;

public sealed class PostalCodeOptions
{
    public bool Enabled { get; init; }
    public int TimeoutSeconds { get; init; } = 3;
    public int CacheDurationHours { get; init; } = 24;
}
