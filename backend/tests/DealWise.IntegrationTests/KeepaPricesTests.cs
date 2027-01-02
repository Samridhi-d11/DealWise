using DealWise.IntegrationTests.Accounts;

namespace DealWise.IntegrationTests;

public sealed class KeepaPricesTests
{
    [Fact]
    public async Task Reads_keepa_minutes_and_paise_and_keeps_gaps()
    {
        var prices = await new KeepaStub("B0TEST0001").Prices().ReadAsync("B0TEST0001", default);
        Assert.Equal([100m, null, 90m], prices.Select(p => p.Price));
        Assert.Equal(new DateTime(2011, 1, 1, 0, 1, 0, DateTimeKind.Utc), prices[0].At);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("[]")]
    [InlineData("""{"products":null}""")]
    [InlineData("""{"products":[{"asin":"B0OTHER000","csv":[[1,100]]}]}""")]
    [InlineData("""{"products":[{"asin":"B0TEST0001","csv":null}]}""")]
    public async Task A_useless_answer_gives_no_prices(string body) =>
        Assert.Empty(await new KeepaStub("B0TEST0001", body).Prices().ReadAsync("B0TEST0001", default));
}
