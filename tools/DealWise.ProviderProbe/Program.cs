using System.Text;
using System.Text.Json;
using DealWise.ProviderProbe;
using Microsoft.Extensions.Configuration;

Console.OutputEncoding = Encoding.UTF8;
if (args is not (["--check"] or ["--live"] or ["--shopping"] or ["--extract"] or ["--compare"]))
{
    Console.WriteLine("Use --compare for all providers, --check, --live, --shopping or --extract.");
    return 2;
}

try
{
    var extract = args[0] == "--extract";
    var name = extract ? "TAVILY_API_KEY" : "SERPAPI_API_KEY";
    var key = ProbeCredentials.Read(AppContext.BaseDirectory, () => extract ? null : ReadUserSecret(), name);
    if (string.IsNullOrEmpty(key) || key.Any(char.IsWhiteSpace))
    {
        Console.Error.WriteLine($"Set {name} in tools/DealWise.ProviderProbe/.env and save the file.");
        return 2;
    }

    if (args[0] == "--check")
    {
        Console.WriteLine("A local SerpApi key is configured. No search made. Validity is untested.");
        return 0;
    }

    using var client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
    {
        Timeout = TimeSpan.FromSeconds(args[0] == "--compare" ? 65 : 25),
        MaxResponseContentBufferSize = 4 * 1024 * 1024
    };
    if (args[0] == "--compare")
    {
        var tavily = ProbeCredentials.Read(AppContext.BaseDirectory, () => null, "TAVILY_API_KEY");
        if (string.IsNullOrWhiteSpace(tavily) || tavily.Any(char.IsWhiteSpace))
            throw new ProbeException("Set TAVILY_API_KEY in the local probe .env.");
        var rows = await new Comparison(client, BrowserProbe.ReadAsync).RunAsync(key, tavily);
        Console.WriteLine(Comparison.Format(rows).Replace(key, "[redacted]").Replace(tavily, "[redacted]"));
        return rows.Any(r => r.Price.HasValue) ? 0 : 1;
    }
    var report = extract
        ? await TavilyExtract.RunAsync(client, key)
        : await new ShoppingSearch(client, args[0] == "--live").RunAsync(key, CancellationToken.None);
    Console.WriteLine(report.Replace(key, "[redacted]", StringComparison.Ordinal));
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error switch
    {
        ProbeException failure => failure.Message,
        JsonException => "Invalid provider JSON.",
        OperationCanceledException => "Search timed out or was cancelled.",
        HttpRequestException => "Connection failed. Check network access to the provider.",
        _ => "Check local configuration and provider availability."
    });
    return 1;
}

static string? ReadUserSecret()
{
    using var configuration = new ConfigurationBuilder()
        .AddUserSecrets<Program>(optional: true, reloadOnChange: false)
        .Build() as ConfigurationRoot;
    return configuration?["Providers:SerpApi:ApiKey"];
}
