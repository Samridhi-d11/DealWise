using System.Text.Json.Serialization;

namespace DealWise.Application.Search;

// Rank is null when the total or the exact variant is unconfirmed. Those offers are never compared.
public sealed record StoreOffer(string MerchantCode, string Merchant, string Title, string Url, decimal? Price,
    decimal? DeliveryCharge, decimal? Total, string Availability, bool ExactVariant, int? Rank,
    decimal? Rating, int? RatingCount, [property: JsonIgnore] string ExternalId);

public sealed record VariantChoice(string Label, string Query);

// IsOutdated marks an earlier answer, shown because the stores could not be checked now.
public sealed record SearchResult(string Product, string Variant, Guid? VariantId, bool IsSample,
    DateTime ObservedAt, bool HasWinner, StoreOffer[] Offers, VariantChoice[] Choices, string? Suggestion = null,
    bool IsOutdated = false);
