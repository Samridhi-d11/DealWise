using DealWise.Domain.Shared;

namespace DealWise.Domain.Benefits;

// One dated version of one earning rate. Rates on a card are alternatives and never add up.
public sealed class CardBenefit : AuditableEntity
{
    public required long CardProductId { get; init; }
    public long? MerchantId { get; init; }
    public long? MembershipPlanId { get; init; }
    public long? RewardProgramId { get; init; }
    public required string BenefitCode { get; init; }
    public required BenefitCalculation Calculation { get; init; }
    public required decimal BenefitValue { get; init; }
    public decimal? SpendUnit { get; init; }
    public decimal? MinimumSpend { get; init; }
    public decimal? MaximumBenefit { get; init; }
    public CapPeriod? CapPeriod { get; init; }
    public SpendChannel SpendChannel { get; init; }
    public short Priority { get; init; }
    public required DateTime ValidFrom { get; init; }
    public DateTime? ValidUntil { get; init; }
    public required string SourceUrl { get; init; }
    public DateTime? VerifiedAt { get; init; }

    public bool IsVerifiedOn(DateTime instant) =>
        VerifiedAt is not null && ValidFrom <= instant && (ValidUntil is null || instant < ValidUntil);
}
