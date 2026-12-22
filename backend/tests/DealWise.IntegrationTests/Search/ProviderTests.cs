using System.Net;
using DealWise.Application.Search;
using DealWise.Domain.Products;
using DealWise.Infrastructure.Search;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace DealWise.IntegrationTests.Search;

public sealed class ProviderTests
{
    private const string Secret = "fixture-key";
    private static readonly Store Amazon = new(1, "AMAZON", "Amazon", "amazon.in", "/");
    private static readonly Store Samsung = new(2, "SAMSUNG", "Samsung", "samsung.com", "/in/");
    private static readonly Store Flipkart = new(3, "FLIPKART", "Flipkart", "flipkart.com", "/");

    [Fact]
    public async Task Search_keeps_only_store_pages_and_explicit_rupee_prices()
    {
        var stub = new Stub(HttpStatusCode.OK, """
            {"organic_results":[
              {"title":"Phone A","link":"https://www.amazon.in/Phone-A/dp/B0TEST0001?tag=x",
               "rich_snippet":{"top":{"detected_extensions":{"price":123.5,"currency":"₹","rating":4.26,"reviews":1840},"extensions":["₹123.50","In stock","Free delivery"]}}},
              {"title":"Phone B","link":"https://www.flipkart.com/phone-b/p/itm1",
               "rich_snippet":{"top":{"detected_extensions":{"price":99,"currency":"$"},"extensions":["₹40 delivery"]},"bottom":{"detected_extensions":{"rating":4.9}}}},
              {"title":"Phone C","link":"https://www.flipkart.com/phone-c/p/itm2","rich_snippet":{"bottom":{"detected_extensions":{"price":75,"currency":"₹","rating":9,"reviews":3}}},"snippet":"Currently unavailable. Free delivery over ₹499"},
              {"title":"Listing page","link":"https://www.flipkart.com/search?q=phone"},
              {"title":"Lookalike","link":"https://amazon.in.example.org/dp/B0TEST0001"},
              {"title":"Insecure","link":"http://www.amazon.in/dp/B0TEST0001"},
              {"title":"Region","link":"https://www.samsung.com/us/phones/galaxy/a"},
              {"title":12,"link":"https://www.amazon.in/dp/B0TEST0002"}
            ]}
            """);
        var found = await Source(stub).SearchAsync("phone & more", [Amazon, Samsung, Flipkart], default);
        Assert.Equal(["Phone A", "Phone B", "Phone C"], found.Select(f => f.Title));
        Assert.Equal((123.5m, 0m, Availability.InStock), (found[0].Price, found[0].DeliveryCharge, found[0].Availability));
        Assert.Equal("https://www.amazon.in/Phone-A/dp/B0TEST0001", found[0].Link.Url);
        Assert.Equal((null, 40m, Availability.Unknown), (found[1].Price, found[1].DeliveryCharge, found[1].Availability));
        Assert.Equal((75m, null, Availability.OutOfStock), (found[2].Price, found[2].DeliveryCharge, found[2].Availability));
        Assert.Equal(new FoundRating(4.26m, 1840), found[0].Rating);
        Assert.Null(found[1].Rating);
        Assert.Null(found[2].Rating);
        Assert.Contains("phone%20%26%20more", stub.Address);
        Assert.Contains("site%3Asamsung.com%2Fin", stub.Address);
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized, "private")]
    [InlineData(HttpStatusCode.TooManyRequests, "private")]
    [InlineData(HttpStatusCode.Found, "private")]
    [InlineData(HttpStatusCode.OK, "not json, private")]
    [InlineData(HttpStatusCode.OK, "{\"error\":\"private\"}")]
    [InlineData(HttpStatusCode.OK, "{\"organic_results\":{}}")]
    public async Task Search_failures_never_retry_or_leak(HttpStatusCode status, string body)
    {
        var stub = new Stub(status, body);
        var error = await Assert.ThrowsAsync<SourceUnavailableException>(
            () => Source(stub).SearchAsync("phone", [Amazon], default));
        Assert.DoesNotContain("private", error.ToString());
        Assert.DoesNotContain(Secret, error.ToString());
        Assert.Equal(1, stub.Count);
    }

    [Fact]
    public async Task An_empty_page_is_not_a_failure() =>
        Assert.Empty(await Source(new Stub(HttpStatusCode.OK,
            """{"error":"Google hasn't returned any results for this query."}""")).SearchAsync("phone", [Amazon], default));

    [Theory]
    [InlineData("₹ 1,299\nMRP ₹1,999", 1299)]
    [InlineData("EMI from ₹99 per month\n₹1,299.50\nM.R.P.: ₹1,999", 1299.50)]
    public void Page_price_needs_the_mrp_line_after_it(string text, decimal expected) =>
        Assert.Equal(expected, TavilyPrices.Read(text)?.Price);

    [Theory]
    [InlineData("₹1,299")]
    [InlineData("Save ₹500\nwith exchange")]
    [InlineData("₹1,299\nMRP ₹1,999\n₹1,499\nMRP ₹1,999")]
    public void Unclear_page_prices_stay_unknown(string text) => Assert.Null(TavilyPrices.Read(text));

    [Fact]
    public void Page_lines_stop_at_the_price() =>
        Assert.Equal(["Phone A (Black, 256 GB)", "8 GB RAM"],
            TavilyPrices.Read("Phone A (Black, 256 GB)\r\n\n 8 GB RAM \n₹1,299\nMRP ₹1,999\nPhone B 12 GB RAM")!.Lines);

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError, "{}")]
    [InlineData(HttpStatusCode.OK, "broken")]
    [InlineData(HttpStatusCode.OK, """{"results":[{"url":"https://unrequested.example","raw_content":"₹1\nMRP 2"}]}""")]
    public async Task Price_details_fail_quietly(HttpStatusCode status, string body)
    {
        var details = new TavilyPrices(new HttpClient(new Stub(status, body)) { BaseAddress = new("https://api.invalid/") }, Options());
        Assert.Empty(await details.ReadAsync(["https://www.amazon.in/dp/B0TEST0001"], default));
    }

    [Theory]
    [InlineData("Testing", "Providers:Sample:Enabled")]
    [InlineData("Testing", "Providers:SerpApi:Enabled")]
    public void Unsafe_provider_settings_stop_the_host(string environment, string key)
    {
        using var factory = new TestApiFactory();
        using var app = factory.WithWebHostBuilder(host => host.UseEnvironment(environment)
            .UseSetting(key, "true").ConfigureAppConfiguration(settings =>
                settings.AddInMemoryCollection(new Dictionary<string, string?> { [key] = "true" })));
        var error = Assert.ThrowsAny<Exception>(() => app.CreateClient());
        Assert.Contains("Providers:", error.ToString());
    }

    private static SerpApiSource Source(Stub stub) =>
        new(new HttpClient(stub) { BaseAddress = new Uri("https://search.invalid/") }, Options());

    private static IOptionsMonitor<ProviderOptions> Options() => new Fixed(new ProviderOptions { Enabled = true, ApiKey = Secret });

    private sealed class Fixed(ProviderOptions value) : IOptionsMonitor<ProviderOptions>
    {
        public ProviderOptions CurrentValue => value;
        public ProviderOptions Get(string? name) => value;
        public IDisposable? OnChange(Action<ProviderOptions, string?> listener) => null;
    }

    private sealed class Stub(HttpStatusCode status, string body) : HttpMessageHandler
    {
        public int Count { get; private set; }
        public string Address { get; private set; } = string.Empty;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            Count++;
            Address = request.RequestUri!.AbsoluteUri;
            return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body) });
        }
    }
}
