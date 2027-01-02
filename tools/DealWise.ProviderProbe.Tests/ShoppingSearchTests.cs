using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;
using Xunit;

namespace DealWise.ProviderProbe.Tests;

public sealed class ShoppingSearchTests
{
    [Fact]
    public void Organic_results_require_a_scoped_domain_and_explicit_currency()
    {
        using var data = JsonDocument.Parse("""
            {"organic_results":[
              {"link":"https://www.amazon.in/dp/test","rich_snippet":{"top":{"detected_extensions":{"price":123,"currency":"₹"}}}},
              {"link":"https://www.samsung.com/in/test","rich_snippet":{"top":{"detected_extensions":{"price":42}}}},
              {"link":"https://www.samsung.com/us/test","title":"wrong region"},
              {"link":"https://amazon.in.example.org/test","title":"lookalike"}
            ]}
            """);
        var report = ShoppingReport.Format(data.RootElement, default, default, true);
        Assert.Contains("2 candidates", report);
        Assert.Contains("Amazon | INR 123.00", report);
        Assert.Contains("Samsung | price unknown", report);
        Assert.DoesNotContain("wrong region", report);
        Assert.DoesNotContain("lookalike", report);
        Assert.Contains("site:tatacliq.com", ShoppingSearch.OrganicQuery);
    }

    [Fact]
    public async Task One_search_reports_both_sizes_without_claiming_a_winner()
    {
        const string fixture = """
            {"shopping_results":[
              {"title":"S25 Mint 128 GB","source":"Flipkart","price":"₹57,999","extracted_price":57999,
               "product_link":"https://www.google.com/search?q=phone"},
              {"title":"S25 Mint 256 GB","source":"FLIPKART","price":"₹63,999","extracted_price":63999,
               "rating":4.6,"reviews":235,"delivery":"Tomorrow","immersive_product_page_token":"sensitive",
               "link":"https://www.flipkart.com/product?token=sensitive"}
            ]}
            """;
        var handler = new Stub(HttpStatusCode.OK, fixture);
        using var client = new HttpClient(handler);
        var report = await new ShoppingSearch(client).RunAsync("fixture", default);
        Assert.Equal(1, handler.Count);
        Assert.Contains("2 candidates | 1 distinct source", report);
        Assert.Contains("INR 63999.00 | S25 Mint 256 GB", report);
        Assert.Contains("INR 57999.00 | S25 Mint 128 GB", report);
        Assert.Contains("https://www.flipkart.com/product", report);
        Assert.Contains("Unverified candidates", report);
        Assert.DoesNotContain("sensitive", report);
        Assert.DoesNotContain("google.com", report);
    }

    [Theory]
    [InlineData("Amazon.in", true)]
    [InlineData("Flipkart", true)]
    [InlineData("Samsung.com", true)]
    [InlineData("Flipshope", false)]
    [InlineData("Unknown", false)]
    [InlineData("amazon.in.example.com", false)]
    public void Only_allowed_source_labels_are_reported(string source, bool allowed)
    {
        var deal = Deal.Read(JsonSerializer.SerializeToElement(new { source }));
        Assert.Equal(allowed, RetailerScope.Accept(deal));
    }

    [Theory]
    [InlineData(401)]
    [InlineData(429)]
    [InlineData(500)]
    [InlineData(302)]
    public async Task Provider_errors_do_not_leak_or_retry(int status)
    {
        var handler = new Stub((HttpStatusCode)status, "private message");
        using var client = new HttpClient(handler);
        var error = await Assert.ThrowsAsync<ProbeException>(
            () => new ShoppingSearch(client).RunAsync("fixture", default));
        Assert.DoesNotContain("private", error.Message);
        Assert.Equal(1, handler.Count);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"error\":\"sensitive\"}")]
    [InlineData("{\"shopping_results\":{}}")]
    public void Missing_results_are_reported_as_failures(string json)
    {
        using var data = JsonDocument.Parse(json);
        var error = Assert.Throws<ProbeException>(() => ShoppingReport.Format(data.RootElement, default, default));
        Assert.DoesNotContain("sensitive", error.Message);
    }

    [Fact]
    public void Empty_results_are_distinct_from_errors()
    {
        using var data = JsonDocument.Parse("""{"shopping_results":[]}""");
        Assert.Contains("0 candidates", ShoppingReport.Format(data.RootElement, default, default));
    }

    [Theory]
    [InlineData("$12", 12)]
    [InlineData("₹0", 0)]
    [InlineData("₹20", -1)]
    public void Rejects_unsupported_prices_and_lookalike_domains(string price, decimal amount)
    {
        var item = JsonSerializer.SerializeToElement(new
        {
            price, extracted_price = amount, link = "https://fakeflipkart.com/test"
        });
        var deal = Deal.Read(item);
        Assert.Null(deal.Price);
        Assert.Null(deal.Url);
    }

    private sealed class Stub(HttpStatusCode status, string body) : HttpMessageHandler
    {
        public int Count { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            Count++;
            var uri = Assert.IsType<Uri>(request.RequestUri);
            Assert.Equal("https://serpapi.com/search.json", uri.GetLeftPart(UriPartial.Path));
            var query = QueryHelpers.ParseQuery(uri.Query);
            Assert.Equal("google_shopping", query["engine"].ToString());
            Assert.Equal("in", query["gl"].ToString());
            Assert.Equal(ShoppingSearch.Query, query["q"].ToString());
            Assert.Equal(ShoppingSearch.Location, query["location"].ToString());
            Assert.Equal("fixture", query["api_key"].ToString());
            return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body) });
        }
    }
}
