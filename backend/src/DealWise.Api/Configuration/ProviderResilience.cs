using Microsoft.Extensions.Http.Resilience;
using Polly;

namespace DealWise.Api.Configuration;

// One retry, then a pause for a provider that keeps failing. The client timeout still covers every attempt.
internal static class ProviderResilience
{
    internal static IHttpClientBuilder AddProviderResilience(this IHttpClientBuilder client)
    {
        client.AddHttpMessageHandler(() => new PausedProviderHandler());
        client.AddResilienceHandler("provider", pipeline => pipeline
            .AddRetry(new HttpRetryStrategyOptions
            {
                MaxRetryAttempts = 1, Delay = TimeSpan.FromMilliseconds(300), UseJitter = true,
                ShouldRetryAfterHeader = false,
                ShouldHandle = attempt => ValueTask.FromResult(IsTransient(attempt.Outcome))
            })
            .AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
            {
                MinimumThroughput = 6, FailureRatio = 0.5, SamplingDuration = TimeSpan.FromMinutes(1),
                BreakDuration = TimeSpan.FromSeconds(30),
                ShouldHandle = attempt => ValueTask.FromResult(IsTransient(attempt.Outcome))
            }));
        return client;
    }

    // Only a lost connection or a server fault. A refused key, a used-up quota or a timeout would fail or cost again.
    private static bool IsTransient(Outcome<HttpResponseMessage> outcome) =>
        outcome.Exception is HttpRequestException || (int?)outcome.Result?.StatusCode >= 500;
}
