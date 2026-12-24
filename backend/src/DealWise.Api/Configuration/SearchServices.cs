using DealWise.Application.Insights;
using DealWise.Application.Search;
using DealWise.Infrastructure.Insights;
using DealWise.Infrastructure.Search;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DealWise.Api.Configuration;

internal static class SearchServices
{
    internal static void AddProductSearch(this WebApplicationBuilder builder)
    {
        var services = builder.Services;
        if (AddProvider(builder, "SerpApi", SerpApiSource.Name))
        {
            AddClient<IProductSource, SerpApiSource>(services, SerpApiSource.Name, "https://serpapi.com/");
            AddClient<IStoreQuotes, SerpApiShopping>(services, SerpApiSource.Name, "https://serpapi.com/");
            AddClient<IInsightSource, AmazonInsights>(services, SerpApiSource.Name, "https://serpapi.com/");
        }
        var pages = AddProvider(builder, "Tavily", TavilyPrices.Name);
        if (pages) AddClient<IPriceDetails, TavilyPrices>(services, TavilyPrices.Name, "https://api.tavily.com/");
        if (AddProvider(builder, "Gemini", GeminiClient.Name)) AddGemini(services, pages);

        if (AddProvider(builder, "Keepa", KeepaPrices.Name))
        {
            AddClient<KeepaPrices, KeepaPrices>(services, KeepaPrices.Name, "https://api.keepa.com/");
            services.AddSingleton<KeepaAsked>();
            services.AddScoped<KeepaImport>();
        }

        // Sample products never mix with live results and never leave development.
        var sample = builder.Configuration.GetValue<bool>("Providers:Sample:Enabled");
        if (sample && !builder.Environment.IsDevelopment())
            throw new InvalidOperationException("Providers:Sample is only allowed in Development.");
        if (sample && services.All(s => s.ServiceType != typeof(IProductSource)))
        {
            services.AddSingleton<IProductSource, SampleSource>();
            services.RemoveAll<IInsightSource>();
            services.AddSingleton<IInsightSource, SampleInsights>();
        }
        AddSampleHistory(builder);
    }

    // The AI suggests spellings on its own. Reading store pages also needs their text from Tavily.
    private static void AddGemini(IServiceCollection services, bool pages)
    {
        AddClient<GeminiClient, GeminiClient>(services, GeminiClient.Name, "https://generativelanguage.googleapis.com/");
        services.AddScoped<ISpellingHelper, GeminiSpelling>();
        if (!pages) return;
        AddClient<IPageText, TavilyPrices>(services, TavilyPrices.Name, "https://api.tavily.com/");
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
            .Validate(o => o.IsValid, $"Check Providers:{section}. An enabled provider needs a key and a timeout up to 20 seconds.")
            .ValidateOnStart();
        return settings.GetValue<bool>("Enabled");
    }

    private static void AddClient<TService, TClient>(IServiceCollection services, string name, string address)
        where TService : class where TClient : class, TService =>
        services.AddHttpClient<TService, TClient>((provider, client) =>
        {
            var options = provider.GetRequiredService<Microsoft.Extensions.Options.IOptionsMonitor<ProviderOptions>>().Get(name);
            client.BaseAddress = new Uri(address);
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
            client.MaxResponseContentBufferSize = 4 * 1024 * 1024;
        }).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            AllowAutoRedirect = false, UseCookies = false,
            AutomaticDecompression = System.Net.DecompressionMethods.All
        }).RemoveAllLoggers().AddProviderResilience();
}
