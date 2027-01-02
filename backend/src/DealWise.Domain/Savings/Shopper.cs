using DealWise.Domain.Benefits;
using DealWise.Domain.Cards;

namespace DealWise.Domain.Savings;

public sealed record PaymentCard(Guid Id, long BankId, long CardProductId, CardType Type,
    IReadOnlyList<CardBenefit> Benefits);

public sealed record Shopper(IReadOnlyList<PaymentCard> Cards, IReadOnlySet<long> ActivePlans,
    IReadOnlyDictionary<long, RewardProgram> Programs);
