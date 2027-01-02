using DealWise.Domain.Prices;

namespace DealWise.UnitTests.Prices;

public sealed class PriceHistoryTests
{
    private static readonly DateTime Now = new(2026, 12, 22, 12, 0, 0, DateTimeKind.Utc);
    private static readonly TimeSpan Day = TimeSpan.FromDays(1);

    private static SeenPrice Seen(double daysAgo, decimal price, string store = "Amazon") =>
        new(Now.AddDays(-daysAgo), price, store);

    private static PriceHistory Read(params SeenPrice[] prices) => PriceHistory.From(prices, Now, Day);

    // Twenty past days across 100 days at 100 to 200, then one current price.
    private static PriceHistory Full(decimal? current)
    {
        var past = Enumerable.Range(0, 20).Select(i => Seen(5 + i * 5, i == 10 ? 100 : 150 + i));
        return Read([.. past, .. current is { } price ? new[] { Seen(0.1, price) } : []]);
    }

    [Theory]
    [InlineData(100, 0, PriceAdvice.NearLowest)]
    [InlineData(103, 3, PriceAdvice.NearLowest)]
    [InlineData(104, 4, PriceAdvice.Typical)]
    [InlineData(114.9, 14.9, PriceAdvice.Typical)]
    [InlineData(115, 15, PriceAdvice.High)]
    [InlineData(90, 0, PriceAdvice.NearLowest)]
    public void Compares_the_current_price_with_the_lowest(double price, double percent, PriceAdvice advice)
    {
        var history = Full((decimal)price);
        Assert.Equal(((decimal?)(decimal)percent, advice), (history.PercentAboveLowest, history.Advice));
    }

    [Fact]
    public void Gives_no_advice_without_a_current_price()
    {
        var history = Full(null);
        Assert.Null(history.Current);
        Assert.Null(history.PercentAboveLowest);
        Assert.Equal(PriceAdvice.NoCurrentPrice, history.Advice);
    }

    [Fact]
    public void Needs_enough_days_across_enough_time()
    {
        Assert.Equal(PriceAdvice.NotEnoughHistory, Read().Advice);
        Assert.Null(Read().Lowest);
        Assert.Equal(PriceAdvice.NotEnoughHistory, Read(Seen(200, 100), Seen(0, 100)).Advice);
        var recent = Enumerable.Range(0, 30).Select(i => Seen(i, 100)).ToArray();
        Assert.Equal(PriceAdvice.NotEnoughHistory, Read(recent).Advice);
    }

    [Fact]
    public void Keeps_the_lowest_price_per_day_in_India_for_twelve_months()
    {
        // 18:29 UTC is still 21 December in India and 18:31 UTC is already the 22nd.
        var late = new DateTime(2026, 12, 21, 18, 29, 0, DateTimeKind.Utc);
        var history = Read(new(late, 120, "Amazon"), new(late.AddMinutes(-5), 110, "Croma"),
            new(late.AddMinutes(2), 130, "Amazon"), Seen(400, 1), Seen(-1, 2));
        Assert.Equal([new(new(2026, 12, 21), 110, "Croma"), new(new(2026, 12, 22), 130, "Amazon")], history.Days);
        Assert.Equal(new DateOnly(2025, 12, 22), DateOnly.FromDateTime(PriceHistory.Start(Now).AddMinutes(330)));
    }

    [Fact]
    public void Current_price_uses_the_latest_from_each_store()
    {
        var history = Read(Seen(0.5, 90), Seen(0.1, 120), Seen(0.2, 110, "Croma"));
        Assert.Equal((110m, "Croma"), (history.Current!.Price, history.Current.Merchant));
        Assert.Equal(90, history.Lowest!.Price);
        // The most recent day wins when a low repeats.
        Assert.Equal(new DateOnly(2026, 12, 20), Read(Seen(9, 90), Seen(2, 90), Seen(1, 95)).Lowest!.Date);
    }
}
