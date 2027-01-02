using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;

namespace DealWise.IntegrationTests;

public sealed class HealthTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _app;

    public HealthTests(TestApiFactory app) => _app = app;

    [Fact]
    public async Task Health_returns_ok_without_external_dependencies()
    {
        using var client = _app.CreateClient();
        var body = await client.GetFromJsonAsync<Dictionary<string, string>>("/api/v1/health");
        Assert.Equal("ok", body?["status"]);
    }

    [Fact]
    public async Task Swagger_documents_the_health_controller_in_development()
    {
        using var development = _app.WithWebHostBuilder(host => host.UseEnvironment("Development"));
        using var client = development.CreateClient();
        var doc = await client.GetFromJsonAsync<JsonElement>("/swagger/v1/swagger.json");
        Assert.True(doc.GetProperty("paths").TryGetProperty("/api/v1/health", out _));
        Assert.Equal("DealWise API", doc.GetProperty("info").GetProperty("title").GetString());
    }

    [Theory]
    [InlineData("/swagger/index.html")]
    [InlineData("/swagger/v1/swagger.json")]
    public async Task Swagger_is_unavailable_in_production(string path)
    {
        using var production = _app.WithWebHostBuilder(host => host.UseEnvironment("Production"));
        using var client = production.CreateClient();
        using var response = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }
}
