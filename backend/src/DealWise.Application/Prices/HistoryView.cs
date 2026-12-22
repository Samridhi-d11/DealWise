using DealWise.Domain.Prices;

namespace DealWise.Application.Prices;

public sealed record HistoryView(DateOnly From, DateOnly To, DayPrice[] Days, DayPrice? Lowest, DayPrice? Highest,
    DayPrice? Current, decimal? PercentAboveLowest, string Advice);

public interface IPriceReader
{
    Task<SeenPrice[]> ReadAsync(Guid variant, DateTime since, CancellationToken token);
}
