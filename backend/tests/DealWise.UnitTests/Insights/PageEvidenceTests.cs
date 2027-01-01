using DealWise.Application.Insights;

namespace DealWise.UnitTests.Insights;

public sealed class PageEvidenceTests
{
    private const string Page = """
        Aster N5   Bank offer: 10% off up to ₹1,500 with HDFC cards.
        Use code SAVE500 for ₹500 off above ₹9,999.
        Review: Battery lasts
        two days. Review: The camera is weak at night.
        """;

    private static PageInsight Check(ClaimedTopic?[]? topics = null, ClaimedOffer?[]? offers = null) =>
        PageEvidence.Check(Page, new PageClaims(topics, offers));

    [Fact]
    public void Keeps_topics_whose_quote_is_on_the_page()
    {
        var reviews = Check(
            [new("Battery", "positive", "battery lasts two days"),
                new("Camera", "Negative", "The camera is weak at night.")]).Reviews!;
        Assert.Equal([Sentiment.Positive, Sentiment.Negative], reviews.Topics.Select(t => t.Sentiment));
        Assert.True(reviews.WrittenByAi);
        Assert.Equal("Some buyers liked the battery and disliked the camera.", reviews.Summary);
    }

    [Theory]
    [InlineData("Screen", "Positive", "The screen is brilliant.")]
    [InlineData("Battery", "Fantastic", "Battery lasts two days")]
    [InlineData("Battery", "7", "Battery lasts two days")]
    [InlineData("", "Positive", "Battery lasts two days")]
    [InlineData("Battery", "Positive", "days")]
    [InlineData(null, null, null)]
    public void Drops_unproven_topics_and_the_summary_with_them(string? name, string? sentiment, string? quote) =>
        Assert.Null(Check([new(name, sentiment, quote), null]).Reviews);

    [Fact]
    public void A_summary_names_only_proven_topics()
    {
        const string quote = "Battery lasts two days";
        var summary = Check([new("Battery life", "Positive", quote), new("USB port", "Positive", quote),
            new("Fit", "Mixed", quote), new("Price", "Negative", quote),
            new("Screen", "Positive", "The screen is brilliant.")]).Reviews!.Summary;
        Assert.Equal("Some buyers liked the battery life and USB port, had mixed views on the fit and disliked the price.",
            summary);
    }

    [Fact]
    public void Offer_amounts_and_codes_must_be_in_the_quote()
    {
        const string quote = "Use code SAVE500 for ₹500 off above ₹9,999.";
        var proven = Assert.Single(Check(offers: [new("Coupon", "₹500 off", "SAVE500", 500, 9999, quote)]).Offers);
        Assert.Equal((OfferKind.Coupon, "SAVE500", 500m, 9999m),
            (proven.Kind, proven.Code, proven.Saving, proven.MinimumOrder));

        var invented = Assert.Single(Check(offers: [new("Coupon", "₹5,000 off", "SAVE5000", 5000, 1, quote)]).Offers);
        Assert.Equal((quote, null, null, null),
            (invented.Title, invented.Code, invented.Saving, invented.MinimumOrder));
    }

    [Fact]
    public void Offers_without_a_quote_from_the_page_are_dropped() =>
        Assert.Empty(Check(offers: [new("Bank", "20% off", null, null, null, "20% off with every card"), null]).Offers);

    [Fact]
    public void Missing_lists_are_an_empty_answer()
    {
        var insight = Check();
        Assert.Null(insight.Reviews);
        Assert.Empty(insight.Offers);
    }
}
