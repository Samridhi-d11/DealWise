using System.Net;
using DealWise.Api.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DealWise.IntegrationTests.Search;

public sealed class ResilienceTests
{
    [Fact]
    public async Task A_server_fault_is_tried_once_more()
    {
        var stub = new Stub(HttpStatusCode.BadGateway, HttpStatusCode.OK);
        using var response = await Client(stub).GetAsync("https://provider.invalid/");
        Assert.Equal((HttpStatusCode.OK, 2), (response.StatusCode, stub.Count));
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.TooManyRequests)]
    public async Task A_refused_key_or_used_up_quota_is_not_retried(HttpStatusCode status)
    {
        var stub = new Stub(status);
        using var response = await Client(stub).GetAsync("https://provider.invalid/");
        Assert.Equal((status, 1), (response.StatusCode, stub.Count));
    }

    [Fact]
    public async Task Repeated_faults_pause_the_provider()
    {
        var stub = new Stub(HttpStatusCode.InternalServerError);
        var client = Client(stub);
        for (var call = 0; call < 3; call++) (await client.GetAsync("https://provider.invalid/")).Dispose();
        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetAsync("https://provider.invalid/"));
        Assert.Equal(6, stub.Count);
    }

    private static HttpClient Client(Stub stub)
    {
        var services = new ServiceCollection();
        services.AddHttpClient("test").ConfigurePrimaryHttpMessageHandler(() => stub).AddProviderResilience();
        return services.BuildServiceProvider().GetRequiredService<IHttpClientFactory>().CreateClient("test");
    }

    // Repeats its last answer.
    private sealed class Stub(params HttpStatusCode[] answers) : HttpMessageHandler
    {
        public int Count { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) =>
            Task.FromResult(new HttpResponseMessage(answers[Math.Min(Count++, answers.Length - 1)]));
    }
}
