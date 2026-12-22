using DealWise.Domain.Shared;

namespace DealWise.Domain.Cards;

public sealed class UserCard(long userId, long cardProductId, long? cardNetworkId, string? nickname) : AuditableEntity
{
    public long UserId { get; private set; } = userId;
    public long CardProductId { get; private set; } = cardProductId;
    public long? CardNetworkId { get; private set; } = cardNetworkId;
    public string? Nickname { get; private set; } = nickname;
    public Guid PublicId { get; private set; } = Guid.NewGuid();
    public bool IsActive { get; private set; } = true;

    public void UpdateSelection(long productId, long? networkId, string? label)
    {
        CardProductId = productId;
        CardNetworkId = networkId;
        Nickname = label;
    }
}
