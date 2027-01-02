using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.UserSecrets;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace DealWise.IntegrationTests;

public sealed class ConfigurationTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public ConfigurationTests(TestApiFactory factory) => _factory = factory;

    [Fact]
    public void Api_declares_a_user_secrets_store_without_requiring_saved_credentials()
    {
        var assembly = typeof(Program).Assembly;
        Assert.Single(assembly.GetCustomAttributes(typeof(UserSecretsIdAttribute), false));
        var builder = new ConfigurationBuilder().AddUserSecrets(assembly, optional: true);
        // Inspect registration only. Building the configuration would read local values.
        Assert.NotEmpty(builder.Sources);
    }

    [Fact]
    public void Unknown_api_setting_is_rejected_without_echoing_its_value()
    {
        using var app = _factory.WithWebHostBuilder(host => Override(host, "Api:Typo", "synthetic-marker"));
        var error = Assert.Throws<InvalidOperationException>(() => app.CreateClient());
        Assert.Contains("Typo", error.Message);
        Assert.DoesNotContain("synthetic-marker", error.Message);
    }

    [Fact]
    public void Testing_uses_only_the_shared_configuration()
    {
        var services = _factory.Services;
        Assert.Equal("Testing", services.GetRequiredService<IHostEnvironment>().EnvironmentName);
        var config = services.GetRequiredService<IConfiguration>();
        Assert.Null(config.GetConnectionString("DealWise"));
        Assert.Equal("DealWise API", config["Api:Title"]);
        Assert.Equal("False", config["Api:SwaggerEnabled"], ignoreCase: true);
    }

    [Theory]
    [InlineData("Development", "false")]
    [InlineData("Testing", "true")]
    [InlineData("Production", "true")]
    public async Task Swagger_requires_development_and_explicit_enablement(string environment, string enabled)
    {
        using var app = _factory.WithWebHostBuilder(host =>
        {
            host.UseEnvironment(environment);
            Override(host, "Api:SwaggerEnabled", enabled);
        });
        using var client = app.CreateClient();
        using var response = await client.GetAsync("/swagger/v1/swagger.json");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public void Blank_title_fails_at_startup()
    {
        using var app = _factory.WithWebHostBuilder(host => Override(host, "Api:Title", " "));
        var error = Assert.Throws<OptionsValidationException>(() => app.CreateClient());
        Assert.Contains("Api:Title is required.", error.Failures);
    }

    private static void Override(IWebHostBuilder host, string key, string value) =>
        host.ConfigureAppConfiguration((_, config) =>
            config.AddInMemoryCollection(new Dictionary<string, string?> { [key] = value }));
}
