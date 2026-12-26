namespace DealWise.Application.Saved;

// Price fields are null when no store has a price from the last 24 hours.
// Without DeliveryConfirmed the total is the listed price before delivery.
public sealed record WishlistEntry(Guid VariantId, string Product, string Variant, DateTime SavedAt,
    decimal? Total, string? Merchant, DateTime? ObservedAt, bool DeliveryConfirmed);

public sealed record WishlistProduct(Guid VariantId, string Product, string Variant, DateTime SavedAt);

public sealed record HistoryEntry(Guid Id, string Query, DateTime SearchedAt);

public enum WishlistResult
{
    Saved,
    UnknownProduct,
    Full
}
