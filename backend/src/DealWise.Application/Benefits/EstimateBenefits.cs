using System.Globalization;
using DealWise.Domain.Benefits;

namespace DealWise.Application.Benefits;

public sealed class EstimateBenefits(IWalletReader wallets, TimeProvider clock)
{
    // Null means the store is not in the catalog.
    public async Task<CardEstimate[]?> ExecuteAsync(long owner, BenefitQuery query, CancellationToken token)
    {
        var merchant = await wallets.FindMerchantAsync(query.Merchant, token);
        if (merchant is null) return null;

        var wallet = await wallets.ReadAsync(owner, token);
        var purchase = new Purchase(merchant, query.Amount, SpendChannel.Online,
            clock.GetUtcNow().UtcDateTime, wallet.ActivePlans);
        return wallet.Cards.Select(card => Estimate(card, wallet, purchase))
            .OrderByDescending(c => c.Estimate?.Value ?? -1).ThenBy(c => c.Issuer, StringComparer.Ordinal)
            .ToArray();
    }

    private static CardEstimate Estimate(WalletCard card, Wallet wallet, Purchase purchase)
    {
        var choice = BenefitSelector.Choose(card.Benefits, purchase);
        var own = Describe(choice.Benefit, wallet, purchase.Amount);
        return new CardEstimate(card.PublicId, card.Issuer, card.Name, card.Type.ToString(), card.Nickname,
            choice.Status.ToString(), own, Upgrade(card, wallet, purchase, own));
    }

    private static RateEstimate? Upgrade(WalletCard card, Wallet wallet, Purchase purchase, RateEstimate? own)
    {
        var plans = wallet.Plans.Values.Where(p => p.MerchantId == purchase.MerchantId).Select(p => p.Id);
        var everyPlan = purchase with { ActivePlans = plans.Union(purchase.ActivePlans).ToHashSet() };
        var better = Describe(BenefitSelector.Choose(card.Benefits, everyPlan).Benefit, wallet, purchase.Amount);
        return better?.Value > (own?.Value ?? 0) ? better : null;
    }

    private static RateEstimate? Describe(CardBenefit? benefit, Wallet wallet, decimal amount)
    {
        if (benefit is null) return null;
        var program = benefit.RewardProgramId is { } id ? wallet.Programs.GetValueOrDefault(id) : null;
        var plan = benefit.MembershipPlanId is { } planId ? wallet.Plans.GetValueOrDefault(planId)?.Name : null;
        var value = BenefitValue.Of(benefit, program, amount);
        return new RateEstimate(Label(benefit, program), value.Value, value.Points, value.Capped,
            benefit.MaximumBenefit, benefit.CapPeriod?.ToString(), plan, benefit.SourceUrl, benefit.VerifiedAt!.Value);
    }

    private static string Label(CardBenefit benefit, RewardProgram? program)
    {
        var value = benefit.BenefitValue.ToString("0.##", CultureInfo.InvariantCulture);
        if (benefit.Calculation == BenefitCalculation.Percentage)
            return program is null ? $"{value}% back" : $"{value}% back in {program.Name}";
        var unit = benefit.SpendUnit!.Value.ToString("0.##", CultureInfo.InvariantCulture);
        return $"{value} {program?.Name ?? "points"} per ₹{unit}";
    }
}
