namespace DealWise.Domain.Prices;

// Sample marks an invented earlier price. It is never the current price.
public sealed record SeenPrice(DateTime ObservedAt, decimal Price, string Merchant, bool Sample = false);

// Lowest listed price seen on one day in India, before delivery and offers.
public sealed record DayPrice(DateOnly Date, decimal Price, string Merchant);

public enum PriceAdvice
{
    NotEnoughHistory,
    NoCurrentPrice,
    NearLowest,
    Typical,
    High
}

// Describes what was seen. It never predicts a future price.
public sealed class PriceHistory
{
    public const int Months = 12;
    public const int MinimumDays = 20;
    public const int MinimumSpan = 90;
    private const decimal NearLowestPercent = 3;
    private const decimal HighPercent = 15;
    private static readonly TimeSpan India = new(5, 30, 0);

    private PriceHistory(DayPrice[] days, DayPrice? current) => (Days, Current) = (days, current);

    public IReadOnlyList<DayPrice> Days { get; }
    public DayPrice? Current { get; }
    public DayPrice? Lowest => Days.MinBy(d => (d.Price, -d.Date.DayNumber));
    public DayPrice? Highest => Days.MinBy(d => (-d.Price, -d.Date.DayNumber));
    public decimal? PercentAboveLowest =>
        Current is { } now ? decimal.Round((now.Price - Lowest!.Price) / Lowest.Price * 100, 1) : null;

    public static DateTime Start(DateTime now) => (now + India).Date.AddMonths(-Months) - India;

    public static PriceHistory From(IEnumerable<SeenPrice> prices, DateTime now, TimeSpan freshness)
    {
        var seen = prices.Where(p => p.ObservedAt >= Start(now) && p.ObservedAt <= now).ToArray();
        var days = seen.GroupBy(p => DateOnly.FromDateTime(p.ObservedAt + India))
            .Select(day => ToDay(day.MinBy(p => p.Price)!))
            .OrderBy(d => d.Date).ToArray();
        // Each store counts once with its latest price, so a price that already rose is not called current.
        var current = seen.Where(p => !p.Sample && p.ObservedAt >= now - freshness).GroupBy(p => p.Merchant)
            .Select(store => store.MaxBy(p => p.ObservedAt)!).MinBy(p => p.Price);
        return new PriceHistory(days, current is null ? null : ToDay(current));
    }

    private static DayPrice ToDay(SeenPrice seen) =>
        new(DateOnly.FromDateTime(seen.ObservedAt + India), seen.Price, seen.Merchant);

    public PriceAdvice Advice
    {
        get
        {
            if (Days.Count < MinimumDays || Days[^1].Date.DayNumber - Days[0].Date.DayNumber < MinimumSpan)
                return PriceAdvice.NotEnoughHistory;
            return PercentAboveLowest switch
            {
                null => PriceAdvice.NoCurrentPrice,
                <= NearLowestPercent => PriceAdvice.NearLowest,
                >= HighPercent => PriceAdvice.High,
                _ => PriceAdvice.Typical
            };
        }
    }
}
