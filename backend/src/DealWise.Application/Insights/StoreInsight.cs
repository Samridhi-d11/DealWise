namespace DealWise.Application.Insights;

// WasRead is false when the page could not be opened, which is different from a page without reviews or offers.
public sealed record StoreInsight(string Merchant, string Url, bool ExactVariant, bool WasRead,
    ReviewSummary? Reviews, FoundOffer[] Offers);
