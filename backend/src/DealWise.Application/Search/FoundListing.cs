using DealWise.Domain.Products;

namespace DealWise.Application.Search;

// What a provider reported, before any variant check. Null means the provider did not say.
public sealed record FoundListing(StoreLink Link, string Title, decimal? Price, decimal? DeliveryCharge,
    Availability Availability, FoundRating? Rating = null);

// Out of five, as shown on that store's page.
public sealed record FoundRating(decimal Value, int Count);
