using DealWise.Application.Benefits;
using DealWise.Domain.Savings;

namespace DealWise.Application.Savings;

public sealed record StoreMembership(string Name, bool Applied);

public sealed record ShopperView(Shopper Shopper, IReadOnlyDictionary<Guid, string> CardNames,
    IReadOnlyList<WalletPlan> Memberships)
{
    public static ShopperView From(Wallet wallet) => new(
        new Shopper(wallet.Cards.Select(c => new PaymentCard(c.PublicId, c.BankId, c.CardProductId, c.Type, c.Benefits))
            .ToArray(), wallet.ActivePlans, wallet.Programs),
        // The bank and card name come first: a nickname alone may not say which card to pull out.
        wallet.Cards.ToDictionary(c => c.PublicId,
            c => c.Nickname is null ? $"{c.Issuer} {c.Name}" : $"{c.Issuer} {c.Name} ({c.Nickname})"),
        wallet.Plans.Values.Where(p => wallet.ActivePlans.Contains(p.Id)).ToArray());

    // The shopper's active memberships at this store. Applied means the plan's price depends on it.
    public StoreMembership[] MembershipsFor(long merchant, SavingsPlan plan) =>
        Memberships.Where(m => m.MerchantId == merchant).Select(m => new StoreMembership(m.Name,
            m.Id == plan.Coupon?.MembershipPlanId || m.Id == plan.BankOffer?.MembershipPlanId
            || (m.Id == plan.Reward?.MembershipPlanId && plan.RewardValue?.Value > 0))).ToArray();

    // Name a card only when the plan depends on it.
    public string? CardFor(SavingsPlan plan) =>
        plan.Card is { } card && (plan.BankOffer ?? (object?)plan.Reward) is not null ? CardNames[card.Id] : null;
}
