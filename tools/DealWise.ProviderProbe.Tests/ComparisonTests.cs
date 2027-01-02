using System.Text.Json;
using System.Net.Http.Json;
using Xunit;

namespace DealWise.ProviderProbe.Tests;

public sealed class ComparisonTests
{
    private const string Model = "Samsung Galaxy S25 12GB 256GB Mint";

    [Fact]
    public void Amazon_uses_the_sale_price_before_list_price()
    {
        var row = new Observation("Amazon", "url", null, "").Detail("Playwright",
            Model + "\nIn stock\n₹63,999.00 with 33 percent savings\n₹63,999 \nM.R.P.: ₹94,999.00");
        Assert.Equal(63999m, row.Price);
    }

    [Fact]
    public void Conflicting_quotes_trigger_detail_lookup()
    {
        var items = new[] { 60000, 75000 }.Select(price => new
        {
            title = Model, link = $"https://www.amazon.in/dp/{price}",
            rich_snippet = new { top = new { detected_extensions = new { currency = "INR", price } } }
        });
        var row = Observation.Discover(RetailerScope.All.Single(s => s.Name == "Amazon"),
            JsonSerializer.SerializeToElement(new { organic_results = items }));
        Assert.True(row.NeedsDetail);
    }

    [Theory]
    [InlineData("₹63,999.00\nMRP ₹70,000", 63999)]
    [InlineData("MRP ₹70,000", 0)]
    [InlineData("₹5,999/mo\nMRP ₹70,000", 0)]
    [InlineData("₹63,999\nMRP ₹70,000\nGet stock alert", 0)]
    [InlineData("128 GB\n₹63,999\nMRP ₹70,000", 0)]
    public void Requires_unambiguous_price(string text, int expected)
    {
        var row = new Observation("Croma", "url", null, "").Detail("Tavily", Model + "\n" + text);
        Assert.Equal(expected, row.Price ?? 0);
    }

    [Fact]
    public async Task Seven_searches_use_one_detail_batch_and_only_unresolved_pages_reach_browser()
    {
        var handler = new Fixture();
        using var client = new HttpClient(handler);
        var rows = await new Comparison(client, url =>
        {
            if (url == TavilyExtract.Pages[1]) return Task.FromResult("HTTP 403");
            Assert.Contains("samsung.com", url);
            return Task.FromResult(Model + "\nGet stock alert");
        }).RunAsync("test", "test");
        Assert.Equal(7, handler.Searches);
        Assert.Equal(1, handler.Batches);
        Assert.Equal(7, rows.Length);
        Assert.True(rows.Single(r => r.Store == "Samsung").Unavailable);
        Assert.Contains("prior link", rows.Single(r => r.Store == "Reliance Digital").Trace);
        Assert.Equal(62000m, rows.Single(r => r.Store == "Croma").Price);
        Assert.Contains("Lowest observed listings: Amazon, Croma", Comparison.Format(rows));
    }

    [Fact]
    public void Estimate_is_only_for_unknown_price_with_a_link_and_two_quotes()
    {
        Observation[] rows = [new("A", "a", 60000, ""), new("B", "b", 62000, ""),
            new("C", "c", null, ""), new("D", null, null, ""), new("E", "e", null, "", true)];
        var report = Comparison.Format(rows);
        Assert.Contains("C | Estimate only INR 61000", report);
        Assert.Contains("D | Unknown", report);
        Assert.Contains("E | Unavailable", report);
        Assert.DoesNotContain("Estimate", Comparison.Format(rows[1..]));
    }

    private sealed class Fixture : HttpMessageHandler
    {
        public int Searches;
        public int Batches;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken token)
        {
            if (request.Method == HttpMethod.Post)
            {
                Batches++;
                var body = await request.Content!.ReadAsStringAsync(token);
                Assert.DoesNotContain("amazon.in", body);
                Assert.Contains("samsung.com", body);
                return Reply(new { results = new[] { new { url = "https://www.croma.com/p/1",
                    raw_content = Model + "\n₹62,000\nMRP ₹70,000" } } });
            }
            Searches++;
            var query = request.RequestUri!.Query;
            if (query.Contains("vijaysales")) return new(System.Net.HttpStatusCode.TooManyRequests);
            var link = query.Contains("amazon.in") ? "https://www.amazon.in/dp/1" :
                query.Contains("croma.com") ? "https://www.croma.com/p/1" :
                query.Contains("samsung.com") ? TavilyExtract.Pages[2] : "https://www.other.example/p/1";
            var price = query.Contains("amazon.in") ? 60000 : 0;
            return Reply(new { organic_results = new[] { new { link, title = Model,
                rich_snippet = new { top = new { detected_extensions = new { currency = "INR", price } } } } } });
        }

        private static HttpResponseMessage Reply(object data) => new() { Content = JsonContent.Create(data) };
    }
}
