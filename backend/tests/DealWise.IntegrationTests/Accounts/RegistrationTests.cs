using System.Net;
using System.Net.Http.Json;

namespace DealWise.IntegrationTests.Accounts;

public sealed class RegistrationTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public RegistrationTests(TestApiFactory factory) => _factory = factory;

    [Theory]
    [InlineData("invalid", "560001", HttpStatusCode.BadRequest)]
    [InlineData("sample@example.invalid", "12345", HttpStatusCode.BadRequest)]
    [InlineData("sample@example.invalid", "000001", HttpStatusCode.BadRequest)]
    [InlineData("sample@example.invalid", "560001", HttpStatusCode.ServiceUnavailable)]
    public async Task Invalid_or_unconfigured_requests_fail_safely(string email, string pin, HttpStatusCode expected)
    {
        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-DealWise", "1");
        var request = RegistrationChecks.Sample(email, pin);
        using var response = await client.PostAsJsonAsync("/api/v1/auth/register", request);
        Assert.Equal(expected, response.StatusCode);
        Assert.DoesNotContain(request.Password, await response.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("0", null)]
    [InlineData("1", "cross-site")]
    [InlineData("1", "same-site")]
    public async Task Registration_from_another_site_is_refused(string? header, string? site)
    {
        using var client = _factory.CreateClient();
        if (header is not null) client.DefaultRequestHeaders.Add("X-DealWise", header);
        if (site is not null) client.DefaultRequestHeaders.Add("Sec-Fetch-Site", site);
        using var response = await client.PostAsJsonAsync("/api/v1/auth/register",
            RegistrationChecks.Sample("sample@example.invalid", "560001"));
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
