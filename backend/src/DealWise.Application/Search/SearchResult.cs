namespace DealWise.Application.Search;

// Rank is null when the total or the exact variant is unconfirmed. Those offers are never compared.
public sealed record StoreOffer(string MerchantCode, string Merchant, string Title, string Url, decimal? Price,
    decimal? DeliveryCharge, decimal? Total, string Availability, bool ExactVariant, int? Rank,
    decimal? Rating, int? RatingCount);

public sealed record VariantChoice(string Label, string Query);

public sealed record SearchResult(string Product, string Variant, Guid? VariantId, bool IsSample,
    DateTime ObservedAt, bool HasWinner, StoreOffer[] Offers, VariantChoice[] Choices, string? Suggestion = null);
