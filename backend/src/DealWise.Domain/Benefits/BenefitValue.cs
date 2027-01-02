namespace DealWise.Domain.Benefits;

// Value is null when points have no verified rupee conversion. Rounds down so estimates never overstate.
public sealed record BenefitValue(decimal? Value, decimal? Points, bool Capped)
{
    public static BenefitValue Of(CardBenefit benefit, RewardProgram? program, decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        var earned = benefit.Calculation == BenefitCalculation.Percentage
            ? amount * benefit.BenefitValue / 100
            : decimal.Floor(amount / benefit.SpendUnit!.Value) * benefit.BenefitValue;
        var limited = Math.Min(earned, benefit.MaximumBenefit ?? earned);
        var capped = limited < earned;
        if (benefit.RewardProgramId is null) return new BenefitValue(Paise(limited), null, capped);

        var rate = program is { VerifiedAt: not null } ? program.InrPerPoint : null;
        return new BenefitValue(rate is null ? null : Paise(limited * rate.Value), Paise(limited), capped);
    }

    private static decimal Paise(decimal value) => Math.Round(value, 2, MidpointRounding.ToZero);
}
