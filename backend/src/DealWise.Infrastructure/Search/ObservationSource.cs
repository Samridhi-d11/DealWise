using DealWise.Domain.Products;

namespace DealWise.Infrastructure.Search;

internal static class ObservationSource
{
    // Invented sample prices never mix with real ones, even in one development database. Imported and invented
    // history is for the chart only, so it is left out here too.
    internal static IQueryable<PriceObservation> From(this IQueryable<PriceObservation> prices, bool sample) =>
        sample ? prices.Where(o => o.Provider == SampleSource.Name)
            : prices.Where(o => o.Provider != SampleSource.Name && o.Provider != SampleHistory.Provider
                && o.Provider != KeepaPrices.Name);
}
