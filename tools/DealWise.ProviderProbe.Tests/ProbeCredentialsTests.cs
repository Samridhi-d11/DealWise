using Xunit;

namespace DealWise.ProviderProbe.Tests;

public sealed class ProbeCredentialsTests
{
    [Theory]
    [InlineData(null, "fallback")]
    [InlineData("SERPAPI_API_KEY=", "fallback")]
    [InlineData("SERPAPI_API_KEY=fixture", "fixture")]
    [InlineData("# ignored\nSERPAPI_API_KEY=\"quoted\"", "quoted")]
    public void Reads_only_project_file_or_uses_secrets(string? contents, string expected)
    {
        var root = Directory.CreateTempSubdirectory("dealwise-probe-");
        try
        {
            var project = root.CreateSubdirectory("probe");
            var output = project.CreateSubdirectory("bin/Debug/net10.0");
            File.WriteAllText(Path.Combine(root.FullName, ".env"), "SERPAPI_API_KEY=wrong");
            File.WriteAllText(Path.Combine(project.FullName, "DealWise.ProviderProbe.csproj"), "");
            if (contents != null) File.WriteAllText(Path.Combine(project.FullName, ".env"), contents);

            var actual = ProbeCredentials.Read(output.FullName, () => "fallback");
            Assert.Equal(expected, actual);
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }
}
