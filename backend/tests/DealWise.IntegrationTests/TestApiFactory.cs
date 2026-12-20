using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace DealWise.IntegrationTests;

public sealed class TestApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((context, configuration) =>
        {
            // Keep the host's environment selection but isolate application options.
            var environment = context.HostingEnvironment;
            configuration.Sources.Clear();
            configuration.AddJsonFile(environment.ContentRootFileProvider, "appsettings.json", false, false);
            if (environment.EnvironmentName == "Development")
            {
                configuration.AddJsonFile(environment.ContentRootFileProvider,
                    "appsettings.Development.json", false, false);
            }
        });
    }
}
