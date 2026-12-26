using DealWise.Application.Insights;

namespace DealWise.Infrastructure.Insights;

// Invented page text for trying the feature without keys. It passes the same checks as a real page.
public sealed class SampleInsights : IInsightSource
{
    private const string Page = """
        Coupon SAMPLE250: ₹250 off on orders above ₹5,000.
        Customer review: The battery easily lasts a full day.
        Customer review: Photos look washed out in low light.
        """;

    private static readonly PageClaims Claims = new("Buyers like the battery but find low-light photos weak.",
        [
            new("Battery", nameof(Sentiment.Positive), "The battery easily lasts a full day."),
            new("Camera", nameof(Sentiment.Negative), "Photos look washed out in low light.")
        ],
        [new(nameof(OfferKind.Coupon), "₹250 off", "SAMPLE250", 250, 5000,
            "Coupon SAMPLE250: ₹250 off on orders above ₹5,000.")]);

    public bool IsSample => true;

    // The other sample stores stay unread, so the page shows that case too.
    public bool Reads(ListingPage page) => page.MerchantCode is "AMAZON" or "FLIPKART";

    public Task<IReadOnlyDictionary<string, PageInsight>> ReadAsync(
        IReadOnlyList<ListingPage> pages, CancellationToken token) =>
        Task.FromResult<IReadOnlyDictionary<string, PageInsight>>(
            pages.ToDictionary(p => p.Url, _ => PageEvidence.Check(Page, Claims)));
}
