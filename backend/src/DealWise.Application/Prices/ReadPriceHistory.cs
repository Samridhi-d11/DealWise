using DealWise.Application.Savings;
using DealWise.Domain.Prices;

namespace DealWise.Application.Prices;

public sealed class ReadPriceHistory(IPriceReader reader, TimeProvider clock)
{
    public async Task<HistoryView> ExecuteAsync(Guid variant, CancellationToken token)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var start = PriceHistory.Start(now);
        var seen = await reader.ReadAsync(variant, start, token);
        var history = PriceHistory.From(seen, now, CompareSavings.Freshness);
        return new HistoryView(Day(start), Day(now), [.. history.Days], history.Lowest, history.Highest, history.Current,
            history.PercentAboveLowest, history.Advice.ToString(), seen.Any(p => p.Sample));
    }

    private static DateOnly Day(DateTime instant) => DateOnly.FromDateTime(instant.AddMinutes(330));
}
