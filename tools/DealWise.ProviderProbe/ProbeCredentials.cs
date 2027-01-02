using DotNetEnv;

namespace DealWise.ProviderProbe;

internal static class ProbeCredentials
{
    public static string? Read(string outputDirectory, Func<string?> fallback, string name = "SERPAPI_API_KEY")
    {
        // Resolve from the executable so the caller's working directory cannot select a different .env.
        for (var folder = new DirectoryInfo(outputDirectory); folder != null; folder = folder.Parent)
        {
            if (!File.Exists(Path.Combine(folder.FullName, "DealWise.ProviderProbe.csproj"))) continue;

            var path = Path.Combine(folder.FullName, ".env");
            if (!File.Exists(path)) break;

            var key = Env.NoEnvVars().Load(path)
                .LastOrDefault(pair => pair.Key == name).Value?.Trim();
            if (!string.IsNullOrWhiteSpace(key)) return key;
            break;
        }

        return fallback()?.Trim();
    }
}
