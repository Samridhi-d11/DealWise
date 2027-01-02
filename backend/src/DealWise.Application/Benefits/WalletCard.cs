using DealWise.Domain.Benefits;
using DealWise.Domain.Cards;

namespace DealWise.Application.Benefits;

public sealed record WalletCard(Guid PublicId, long BankId, long CardProductId, string Issuer, string Name,
    CardType Type, string? Nickname, CardBenefit[] Benefits);
