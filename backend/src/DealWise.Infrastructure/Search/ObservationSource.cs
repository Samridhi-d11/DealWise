using DealWise.Domain.Products;

namespace DealWise.Infrastructure.Search;

internal static class ObservationSource
{
    // Invented sample prices never mix with real ones, even in one development database.
    internal static IQueryable<PriceObservation> From(this IQueryable<PriceObservation> prices, bool sample) =>
        sample ? prices.Where(o => o.Provider == SampleSource.Name) : prices.Where(o => o.Provider != SampleSource.Name && o.Provider != SampleHistory.Provider);
}
