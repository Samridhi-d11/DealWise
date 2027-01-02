namespace DealWise.Domain.Savings;

// Published terms allow both offers on one order. Unlisted pairs are treated as incompatible.
public sealed class OfferPair(long offerId, long otherOfferId)
{
    public long OfferId { get; private set; } = offerId;
    public long OtherOfferId { get; private set; } = otherOfferId;
}
