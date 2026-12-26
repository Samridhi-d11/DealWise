using System.Net;
using System.Text;
using DealWise.Infrastructure.Search;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace DealWise.IntegrationTests.Accounts;

// Synthetic Keepa answer: 100.00 from 2011, no offer later, then 90.00.
internal sealed class KeepaStub(string asin, string? body = null) : HttpMessageHandler, IOptionsMonitor<ProviderOptions>
{
    public int Calls { get; private set; }
    public ProviderOptions CurrentValue { get; } = new() { Enabled = true, ApiKey = "synthetic" };
    public ProviderOptions Get(string? name) => CurrentValue;
    public IDisposable? OnChange(Action<ProviderOptions, string?> listener) => null;

    public KeepaPrices Prices() =>
        new(new HttpClient(this) { BaseAddress = new Uri("https://keepa.invalid/") }, this,
            NullLogger<KeepaPrices>.Instance);

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        Calls++;
        var json = body ?? $$"""{"products":[{"asin":"{{asin}}","csv":[[1,10000,2,-1,3,9000],null]}]}""";
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        });
    }
}
