namespace DealWise.Application.Insights;

// Seen on a store page and not checked by anyone. It never changes a price or a saving.
public sealed record FoundOffer(OfferKind Kind, string Title, string? Code, decimal? Saving, decimal? MinimumOrder,
    string Evidence);
