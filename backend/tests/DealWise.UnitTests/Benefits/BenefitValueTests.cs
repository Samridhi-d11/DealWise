using DealWise.Domain.Benefits;

namespace DealWise.UnitTests.Benefits;

public sealed class BenefitValueTests
{
    private static readonly DateTime Now = new(2026, 6, 15, 0, 0, 0, DateTimeKind.Utc);

    private static CardBenefit Rate(decimal value, decimal? cap = null, decimal? unit = null,
        long? program = null) => new()
    {
        CardProductId = 1, BenefitCode = "BASE", BenefitValue = value, MaximumBenefit = cap, SpendUnit = unit,
        CapPeriod = cap is null ? null : CapPeriod.StatementCycle, RewardProgramId = program,
        Calculation = unit is null ? BenefitCalculation.Percentage : BenefitCalculation.PointsPerSpendUnit,
        ValidFrom = Now, SourceUrl = "https://example.invalid", VerifiedAt = Now
    };

    private static RewardProgram Program(decimal? rate, bool verified = true) =>
        new(1, "POINTS", "Points", rate, "https://example.invalid", verified ? Now : null);

    [Theory]
    [InlineData(39999.99, 1999.99, false)]
    [InlineData(40000, 2000, false)]
    [InlineData(40001, 2000, true)]
    public void Cashback_rounds_down_and_stops_at_the_cap(decimal amount, decimal expected, bool capped) =>
        Assert.Equal(new BenefitValue(expected, null, capped), BenefitValue.Of(Rate(5, cap: 2000), null, amount));

    [Fact]
    public void Points_count_complete_spend_units_and_use_the_verified_conversion() =>
        Assert.Equal(new BenefitValue(3m, 12, false),
            BenefitValue.Of(Rate(4, unit: 150, program: 1), Program(0.25m), 599));

    [Fact]
    public void Points_without_a_verified_conversion_have_no_rupee_value()
    {
        var rate = Rate(5, program: 1);
        Assert.Equal(new BenefitValue(null, 50, false), BenefitValue.Of(rate, Program(null), 1000));
        Assert.Equal(new BenefitValue(null, 50, false), BenefitValue.Of(rate, Program(1, verified: false), 1000));
    }
}
