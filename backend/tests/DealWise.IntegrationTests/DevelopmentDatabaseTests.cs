using DealWise.Infrastructure;
using DealWise.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DealWise.IntegrationTests;

public sealed class DevelopmentDatabaseTests
{
    private const string Target = "Server=127.0.0.1;Port=3306;Database=dealwise_dev;User ID=dealwise_app;";

    [Fact]
    public void No_password_keeps_database_disabled()
    {
        var services = new ServiceCollection();
        services.AddDevelopmentDatabase(Settings(Target, null));
        Assert.DoesNotContain(services, item => item.ServiceType == typeof(DealWiseDbContext));
    }

    [Fact]
    public void Local_app_account_registers_the_context_without_opening_a_connection()
    {
        var services = new ServiceCollection();
        services.AddDevelopmentDatabase(Settings(Target, Guid.NewGuid().ToString()));
        Assert.Contains(services, item => item.ServiceType == typeof(DealWiseDbContext));
    }

    [Theory]
    [InlineData("Server=remote.invalid;")]
    [InlineData("User ID=root;")]
    [InlineData("Database=another_database;")]
    [InlineData("Port=3307;")]
    public void Rejects_an_unexpected_target_without_echoing_the_secret(string change)
    {
        var services = new ServiceCollection();
        var marker = Guid.NewGuid().ToString();
        var error = Assert.Throws<InvalidOperationException>(() =>
            services.AddDevelopmentDatabase(Settings(Target + change, marker)));
        Assert.DoesNotContain(marker, error.Message);
    }

    private static IConfiguration Settings(string connection, string? password) =>
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:DealWise"] = connection,
            ["Database:Password"] = password
        }).Build();
}
