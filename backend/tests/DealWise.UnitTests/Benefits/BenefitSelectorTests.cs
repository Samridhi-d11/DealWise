using DealWise.Domain.Benefits;

namespace DealWise.UnitTests.Benefits;

public sealed class BenefitSelectorTests
{
    private const long Amazon = 1, Flipkart = 2, Prime = 10;
    private static readonly DateTime Now = new(2026, 6, 15, 0, 0, 0, DateTimeKind.Utc);

    private static CardBenefit Rate(string code, decimal value, long? merchant = null, long? plan = null,
        SpendChannel channel = SpendChannel.Any, DateTime? from = null, DateTime? until = null,
        bool verified = true, short priority = 0, decimal? minimum = null) => new()
        {
            CardProductId = 1, BenefitCode = code, BenefitValue = value, MerchantId = merchant,
            MembershipPlanId = plan, SpendChannel = channel, Calculation = BenefitCalculation.Percentage,
            ValidFrom = from ?? Now.AddYears(-1), ValidUntil = until, Priority = priority, MinimumSpend = minimum,
            SourceUrl = "https://example.invalid", VerifiedAt = verified ? Now : null
        };

    private static readonly CardBenefit[] AmazonCard =
        [Rate("PRIME", 5, Amazon, Prime), Rate("AMAZON", 3, Amazon), Rate("OTHER", 1)];

    private static Purchase Buy(long merchant, params long[] plans) =>
        new(merchant, 1000, SpendChannel.Online, Now, plans.ToHashSet());

    [Fact]
    public void Prime_member_gets_only_the_prime_rate() =>
        Assert.Equal("PRIME", BenefitSelector.Choose(AmazonCard, Buy(Amazon, Prime)).Benefit!.BenefitCode);

    [Fact]
    public void Without_prime_the_store_rate_applies() =>
        Assert.Equal("AMAZON", BenefitSelector.Choose(AmazonCard, Buy(Amazon)).Benefit!.BenefitCode);

    [Fact]
    public void Prime_does_not_lift_the_fallback_rate_at_other_stores() =>
        Assert.Equal("OTHER", BenefitSelector.Choose(AmazonCard, Buy(Flipkart, Prime)).Benefit!.BenefitCode);

    [Fact]
    public void Validity_includes_the_start_and_excludes_the_end()
    {
        CardBenefit[] versions = [Rate("BASE", 2, until: Now), Rate("BASE", 1, from: Now)];
        Assert.Equal(1, BenefitSelector.Choose(versions, Buy(Amazon)).Benefit!.BenefitValue);
        var before = Buy(Amazon) with { Instant = Now.AddTicks(-1) };
        Assert.Equal(2, BenefitSelector.Choose(versions, before).Benefit!.BenefitValue);
    }

    [Fact]
    public void Unverified_rates_are_never_applied() =>
        Assert.Equal(BenefitStatus.NoVerifiedRate,
            BenefitSelector.Choose([Rate("BASE", 5, verified: false)], Buy(Amazon)).Status);

    [Fact]
    public void Overlapping_versions_and_equal_ties_are_ambiguous()
    {
        CardBenefit[] overlap = [Rate("BASE", 2), Rate("BASE", 1, from: Now)];
        Assert.Equal(BenefitStatus.Ambiguous, BenefitSelector.Choose(overlap, Buy(Amazon)).Status);
        CardBenefit[] tie = [Rate("A", 2, Amazon), Rate("B", 4, Amazon)];
        Assert.Equal(BenefitStatus.Ambiguous, BenefitSelector.Choose(tie, Buy(Amazon)).Status);
        CardBenefit[] ranked = [Rate("A", 2, Amazon, priority: 1), Rate("B", 4, Amazon)];
        Assert.Equal("A", BenefitSelector.Choose(ranked, Buy(Amazon)).Benefit!.BenefitCode);
    }

    [Fact]
    public void Channel_and_minimum_spend_restrict_a_rate()
    {
        CardBenefit[] card = [Rate("ONLINE", 5, channel: SpendChannel.Online, minimum: 1000), Rate("ANY", 1)];
        Assert.Equal("ONLINE", BenefitSelector.Choose(card, Buy(Amazon)).Benefit!.BenefitCode);
        Assert.Equal("ANY", BenefitSelector.Choose(card, Buy(Amazon) with { Amount = 999.99m }).Benefit!.BenefitCode);
        var offline = Buy(Amazon) with { Channel = SpendChannel.Offline };
        Assert.Equal("ANY", BenefitSelector.Choose(card, offline).Benefit!.BenefitCode);
    }
}
