using DealWise.Domain.Prices;

namespace DealWise.Application.Prices;

public interface IPriceReader
{
    Task<SeenPrice[]> ReadAsync(Guid variant, DateTime since, CancellationToken token);
}
