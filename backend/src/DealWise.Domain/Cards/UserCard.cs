using DealWise.Domain.Shared;

namespace DealWise.Domain.Cards;

public sealed class UserCard(long userId, long cardProductId, long? cardNetworkId, string? nickname) : AuditableEntity
{
    public const int MaximumNicknameLength = 80;

    public long UserId { get; private set; } = userId;
    public long CardProductId { get; private set; } = cardProductId;
    public long? CardNetworkId { get; private set; } = cardNetworkId;
    public string? Nickname { get; private set; } = ValidNickname(nickname);
    public Guid PublicId { get; private set; } = Guid.NewGuid();
    public bool IsActive { get; private set; } = true;

    public void UpdateSelection(long productId, long? networkId, string? label)
    {
        CardProductId = productId;
        CardNetworkId = networkId;
        Nickname = ValidNickname(label);
    }

    private static string? ValidNickname(string? nickname) =>
        nickname is null || nickname.Length <= MaximumNicknameLength
            ? nickname : throw new ArgumentException("A nickname has up to 80 characters.", nameof(nickname));
}
