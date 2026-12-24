namespace DealWise.Infrastructure.Identity;

internal sealed class RefreshToken
{
    public long Id { get; private set; }
    public required long UserId { get; init; }
    public required byte[] TokenHash { get; init; }
    public required Guid SessionId { get; init; }
    public required Guid TokenFamilyId { get; init; }
    public required DateTime CreatedAt { get; init; }
    public required DateTime ExpiresAt { get; init; }
    public DateTime? RevokedAt { get; private set; }
    public string? RevocationReason { get; private set; }
    public long? ReplacedByTokenId { get; private set; }

    internal void Revoke(DateTime now, string reason, long? replacement = null)
    {
        RevokedAt = now;
        RevocationReason = reason;
        ReplacedByTokenId = replacement;
    }
}
