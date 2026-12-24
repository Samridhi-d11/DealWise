namespace DealWise.Domain.Benefits;

public enum BenefitStatus
{
    Applied,
    NoVerifiedRate,
    Ambiguous
}

public sealed record BenefitChoice(BenefitStatus Status, CardBenefit? Benefit = null);
