namespace DealWise.Application.Insights;

// IsExactVariant is false when the page may be about another colour, size or storage.
public sealed record ListingPage(string MerchantCode, string Merchant, string ExternalId, string Url,
    bool IsExactVariant);
