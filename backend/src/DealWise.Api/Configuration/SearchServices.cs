using DealWise.Application.Insights;
using DealWise.Application.Search;
using DealWise.Infrastructure.Insights;
using DealWise.Infrastructure.Search;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace DealWise.Api.Configuration;

internal static class SearchServices
{
    private const string SerpApiAddress = "https://serpapi.com/";
    private const string TavilyAddress = "https://api.tavily.com/";
    private const string GeminiAddress = "https://generativelanguage.googleapis.com/";
    private const string KeepaAddress = "https://api.keepa.com/";

    // Insight sources answer in the order added here, so Amazon's own summary comes before the AI.
    internal static void AddProductSearch(this WebApplicationBuilder builder)
    {
        var services = builder.Services;
        if (AddProvider(builder, "SerpApi", SerpApiSource.Name)) AddSerpApi(services);
        var pages = AddProvider(builder, "Tavily", TavilyPrices.Name);
        if (pages) AddClient<IPriceDetails, TavilyPrices>(services, TavilyPrices.Name, TavilyAddress);
        if (AddProvider(builder, "Gemini", GeminiClient.Name)) AddGemini(services, pages);
        if (AddProvider(builder, "Keepa", KeepaPrices.Name)) AddKeepa(services);
        AddSampleProducts(builder);
        AddSampleHistory(builder);
    }

    private static void AddSerpApi(IServiceCollection services)
    {
        AddClient<IProductSource, SerpApiSource>(services, SerpApiSource.Name, SerpApiAddress);
        AddClient<IStoreQuotes, SerpApiShopping>(services, SerpApiSource.Name, SerpApiAddress);
        AddClient<IInsightSource, AmazonInsights>(services, SerpApiSource.Name, SerpApiAddress);
    }

    private static void AddKeepa(IServiceCollection services)
    {
        AddClient<KeepaPrices, KeepaPrices>(services, KeepaPrices.Name, KeepaAddress);
        services.AddSingleton<KeepaAsked>();
        services.AddScoped<KeepaImport>();
    }

    // Sample products never mix with live results and never leave development.
    private static void AddSampleProducts(WebApplicationBuilder builder)
    {
        if (!builder.Configuration.GetValue<bool>("Providers:Sample:Enabled")) return;
        if (!builder.Environment.IsDevelopment())
            throw new InvalidOperationException("Providers:Sample is only allowed in Development.");
        var services = builder.Services;
        if (services.Any(s => s.ServiceType == typeof(IProductSource))) return;
        services.AddSingleton<IProductSource, SampleSource>();
        services.RemoveAll<IInsightSource>();
        services.AddSingleton<IInsightSource, SampleInsights>();
    }

    // The AI suggests spellings on its own. Reading store pages also needs their text from Tavily.
    private static void AddGemini(IServiceCollection services, bool pages)
    {
        AddClient<GeminiClient, GeminiClient>(services, GeminiClient.Name, GeminiAddress);
        services.AddScoped<ISpellingHelper, GeminiSpelling>();
        if (!pages) return;
        AddClient<IPageText, TavilyPrices>(services, TavilyPrices.Name, TavilyAddress);
        services.AddScoped<IPageAnalyst, GeminiAnalyst>();
        services.AddScoped<IInsightSource, PageInsights>();
    }

    // Invented earlier prices for local review. Never outside development.
    private static void AddSampleHistory(WebApplicationBuilder builder)
    {
        if (!builder.Configuration.GetValue<bool>("PriceHistory:Sample")) return;
        if (!builder.Environment.IsDevelopment())
            throw new InvalidOperationException("PriceHistory:Sample is only allowed in Development.");
        builder.Services.AddSingleton(new SampleHistorySettings(true));
    }

    private static bool AddProvider(WebApplicationBuilder builder, string section, string name)
    {
        var settings = builder.Configuration.GetSection("Providers:" + section);
        builder.Services.AddOptions<ProviderOptions>(name).Bind(settings)
            .Validate(o => o.IsValid,
                $"Check Providers:{section}. An enabled provider needs a key and a timeout up to 20 seconds.")
            .ValidateOnStart();
        return settings.GetValue<bool>("Enabled");
    }

    private static void AddClient<TService, TClient>(IServiceCollection services, string name, string address)
        where TService : class where TClient : class, TService =>
        services.AddHttpClient<TService, TClient>((provider, client) =>
        {
            var options = provider.GetRequiredService<IOptionsMonitor<ProviderOptions>>().Get(name);
            client.BaseAddress = new Uri(address);
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
            client.MaxResponseContentBufferSize = 4 * 1024 * 1024;
        }).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            AllowAutoRedirect = false, UseCookies = false,
            AutomaticDecompression = System.Net.DecompressionMethods.All
        }).RemoveAllLoggers().AddProviderResilience();
}
