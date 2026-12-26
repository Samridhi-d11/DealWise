using DealWise.Domain.Shared;

namespace DealWise.Domain.Cards;

public sealed class CardProduct(long bankId, string code, string name, CardType cardType,
    string sourceUrl, DateTime observedUtc) : AuditableEntity
{
    public long BankId { get; private set; } = bankId;
    public string Code { get; private set; } = code;
    public string Name { get; private set; } = name;
    public CardType CardType { get; private set; } = cardType;
    public string SourceUrl { get; private set; } = sourceUrl;
    public DateTime ObservedUtc { get; private set; } = observedUtc;
    public bool IsActive { get; private set; } = true;
}
