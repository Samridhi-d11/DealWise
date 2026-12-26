namespace DealWise.Domain.Benefits;

public static class BenefitSelector
{
    // The most specific eligible rate wins. Fallback rates apply only when nothing narrower matches.
    public static BenefitChoice Choose(IEnumerable<CardBenefit> benefits, Purchase purchase)
    {
        var eligible = benefits.Where(b => Applies(b, purchase)).ToArray();
        if (eligible.Length == 0) return new BenefitChoice(BenefitStatus.NoVerifiedRate);

        // Two live versions of the same rate mean the catalog is wrong. Do not guess.
        if (eligible.DistinctBy(b => b.BenefitCode).Count() != eligible.Length)
            return new BenefitChoice(BenefitStatus.Ambiguous);

        var ranked = eligible.OrderByDescending(Specificity).ThenByDescending(b => b.Priority).Take(2).ToArray();
        var tied = ranked.Length == 2 && Specificity(ranked[0]) == Specificity(ranked[1])
            && ranked[0].Priority == ranked[1].Priority;
        return tied ? new BenefitChoice(BenefitStatus.Ambiguous)
            : new BenefitChoice(BenefitStatus.Applied, ranked[0]);
    }

    private static bool Applies(CardBenefit benefit, Purchase purchase) =>
        benefit.IsVerifiedOn(purchase.Instant)
        && (benefit.MerchantId is null || benefit.MerchantId == purchase.MerchantId)
        && (benefit.MembershipPlanId is not { } plan || purchase.ActivePlans.Contains(plan))
        && (benefit.SpendChannel == SpendChannel.Any || benefit.SpendChannel == purchase.Channel)
        && (benefit.MinimumSpend is null || purchase.Amount >= benefit.MinimumSpend);

    // A store outranks a membership and a channel together, and a membership outranks a channel.
    private static int Specificity(CardBenefit benefit) =>
        (benefit.MerchantId is null ? 0 : 4)
        + (benefit.MembershipPlanId is null ? 0 : 2)
        + (benefit.SpendChannel == SpendChannel.Any ? 0 : 1);
}
