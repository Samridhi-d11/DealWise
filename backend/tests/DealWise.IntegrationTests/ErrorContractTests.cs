using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace DealWise.IntegrationTests;

public sealed class ErrorContractTests
{
    [Theory]
    [InlineData("invalid", HttpStatusCode.BadRequest)]
    [InlineData("failure", HttpStatusCode.InternalServerError)]
    public async Task Exceptions_return_safe_problem_details(string route, HttpStatusCode status)
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var app = factory.WithWebHostBuilder(host => host.ConfigureServices(services =>
            services.AddControllers().AddApplicationPart(typeof(TestErrorsController).Assembly)));
        using var client = app.CreateClient();
        using var response = await client.GetAsync($"/test-errors/{route}");
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal((int)status, body.GetProperty("status").GetInt32());
        Assert.False(string.IsNullOrEmpty(body.GetProperty("traceId").GetString()));
        Assert.DoesNotContain("private diagnostic", body.ToString());
        if (status == HttpStatusCode.BadRequest)
        {
            Assert.Equal("Required", body.GetProperty("errors").GetProperty("Name")[0].GetString());
        }
    }
}
