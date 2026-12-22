using DealWise.Application.PostalCodes;
using DealWise.Infrastructure.PostalCodes;
using Microsoft.Extensions.Options;

namespace DealWise.Api.Configuration;

internal static class PostalServices
{
    internal static void AddPostalLookup(this IServiceCollection services)
    {
        services.AddOptions<PostalCodeOptions>().BindConfiguration("PostalCodes")
            .Validate(o => o.TimeoutSeconds is > 0 and <= 10 && o.CacheDurationHours is > 0 and <= 24)
            .ValidateOnStart();
        services.AddMemoryCache();
        services.AddScoped<LookupPostalCode>();
        services.AddScoped<IPostalCodeProvider, CachedPostalCodeProvider>();
        services.AddHttpClient<PostalCodeClient>((provider, client) =>
        {
            var options = provider.GetRequiredService<IOptions<PostalCodeOptions>>().Value;
            client.BaseAddress = new Uri("https://api.postalpincode.in/pincode/");
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
            client.MaxResponseContentBufferSize = 512 * 1024;
        }).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            AllowAutoRedirect = false, UseCookies = false
        }).RemoveAllLoggers();
    }
}
