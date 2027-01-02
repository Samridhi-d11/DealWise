namespace DealWise.Domain.Cards;

public sealed class CardProductNetwork(long cardProductId, long cardNetworkId)
{
    public long CardProductId { get; private set; } = cardProductId;
    public long CardNetworkId { get; private set; } = cardNetworkId;
}
