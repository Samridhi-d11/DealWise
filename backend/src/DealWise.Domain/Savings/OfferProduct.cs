namespace DealWise.Domain.Savings;

// Listed products limit an offer to themselves. Excluded products never qualify.
public sealed class OfferProduct(long offerId, long productId, bool isExcluded)
{
    public long OfferId { get; private set; } = offerId;
    public long ProductId { get; private set; } = productId;
    public bool IsExcluded { get; private set; } = isExcluded;
}
