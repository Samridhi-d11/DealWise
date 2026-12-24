using System.Diagnostics;

namespace DealWise.ProviderProbe;

internal static class BrowserProbe
{
    public static async Task<string> ReadAsync(string url)
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder != null && !File.Exists(Path.Combine(folder.FullName, "DealWise.ProviderProbe.csproj")))
            folder = folder.Parent;
        if (folder == null) return "Browser helper missing";

        var start = new ProcessStartInfo("node")
        {
            WorkingDirectory = folder.FullName,
            ArgumentList = { "browser/observe.mjs", url },
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = System.Text.Encoding.UTF8,
            CreateNoWindow = true
        };
        start.Environment.Remove("SERPAPI_API_KEY");
        start.Environment.Remove("TAVILY_API_KEY");
        using var process = Process.Start(start);
        if (process == null) return "Browser failed";
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(65));
        var output = process.StandardOutput.ReadToEndAsync();
        var errors = process.StandardError.ReadToEndAsync();
        try
        {
            await process.WaitForExitAsync(timeout.Token);
            await errors;
            return process.ExitCode == 0 ? await output : "Browser helper failed";
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            return "Browser timeout";
        }
    }
}
