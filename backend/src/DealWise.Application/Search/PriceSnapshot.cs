namespace DealWise.Application.Search;

// What one provider reported for one product at one moment.
public sealed record PriceSnapshot(IReadOnlyList<FoundListing> Listings, string Provider, DateTime ObservedAt);
