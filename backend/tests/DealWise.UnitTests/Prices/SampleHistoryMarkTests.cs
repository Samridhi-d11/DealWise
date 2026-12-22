using DealWise.Domain.Prices;

namespace DealWise.UnitTests.Prices;

public sealed class SampleHistoryMarkTests
{
    [Fact]
    public void An_invented_price_is_never_the_current_price()
    {
        var now = new DateTime(2026, 12, 22, 12, 0, 0, DateTimeKind.Utc);
        var history = PriceHistory.From(
            [new SeenPrice(now.AddHours(-1), 10, "Shop", true), new SeenPrice(now.AddHours(-2), 20, "Shop")],
            now, TimeSpan.FromHours(24));
        Assert.Equal(20, history.Current!.Price);
    }
}
