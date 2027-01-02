namespace DealWise.Application.Accounts;

public sealed class UserSession
{
    public required long UserId { get; init; }
    public required Guid SessionId { get; init; }
    public required string RefreshToken { get; init; }
    public required DateTime ExpiresAt { get; init; }
    public required bool Persistent { get; init; }
}
