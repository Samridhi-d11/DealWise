using System.Net;
using DealWise.Application.PostalCodes;
using DealWise.Infrastructure.PostalCodes;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace DealWise.IntegrationTests.Accounts;

public sealed class PostalTests
{
    private sealed class Provider(string json) : HttpMessageHandler
    {
        public int Calls { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            Calls++;
            Assert.Equal("/110001", request.RequestUri!.AbsolutePath);
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json) });
        }
    }

    [Theory]
    [InlineData("garbage", 2)]
    [InlineData("""[{"Status":"Error","PostOffice":null}]""", 2)]
    [InlineData("""[{"Status":"Success","PostOffice":[{"Name":"Sample","Pincode":"110001"}]}]""", 1)]
    public async Task Only_successes_are_cached(string json, int expected)
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var options = Options.Create(new PostalCodeOptions { Enabled = true });
        using var handler = new Provider(json);
        using var http = new HttpClient(handler) { BaseAddress = new Uri("https://postal.invalid/") };
        var lookup = new LookupPostalCode(
            new CachedPostalCodeProvider(
                new PostalCodeClient(http, options, NullLogger<PostalCodeClient>.Instance), cache, options));
        await Assert.ThrowsAsync<FluentValidation.ValidationException>(() => lookup.ExecuteAsync("012345", default));
        await lookup.ExecuteAsync("110001", default);
        await lookup.ExecuteAsync("110001", default);
        Assert.Equal(expected, handler.Calls);
    }

    [Fact]
    public async Task Public_lookup_is_bounded_and_addresses_require_authentication()
    {
        await using var app = new TestApiFactory();
        using var client = app.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/addresses")).StatusCode);
        const string route = "/api/v1/postal-codes/";
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync(route + "012345")).StatusCode);
        for (var i = 0; i < 29; i++)
            Assert.Equal(HttpStatusCode.ServiceUnavailable, (await client.GetAsync(route + "110001")).StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, (await client.GetAsync(route + "110001")).StatusCode);
    }
}
