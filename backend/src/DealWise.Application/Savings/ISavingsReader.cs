using DealWise.Domain.Savings;

namespace DealWise.Application.Savings;

public interface ISavingsReader
{
    Task<CurrentPrice[]> PricesAsync(IReadOnlyCollection<Guid> variants, DateTime since, CancellationToken token);
    Task<OfferBook> OffersAsync(IReadOnlyCollection<long> merchants, DateTime instant, CancellationToken token);
}
