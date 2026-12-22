namespace DealWise.Application.Saved;

// Price fields are null when no store has a complete price from the last 24 hours.
public sealed record WishlistEntry(Guid VariantId, string Product, string Variant, DateTime SavedAt,
    decimal? Total, string? Merchant, DateTime? ObservedAt);

public sealed record WishlistProduct(Guid VariantId, string Product, string Variant, DateTime SavedAt);

public sealed record HistoryEntry(Guid Id, string Query, DateTime SearchedAt);

public enum WishlistResult
{
    Saved,
    UnknownProduct,
    Full
}
