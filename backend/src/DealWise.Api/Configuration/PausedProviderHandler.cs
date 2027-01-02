using Polly.CircuitBreaker;

namespace DealWise.Api.Configuration;

// Reports a paused provider as an ordinary connection failure, which every provider client already handles.
internal sealed class PausedProviderHandler : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        try
        {
            return await base.SendAsync(request, token);
        }
        catch (BrokenCircuitException)
        {
            throw new HttpRequestException("The provider is paused after repeated failures.");
        }
    }
}
