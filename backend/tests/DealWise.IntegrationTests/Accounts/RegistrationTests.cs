using System.Net;
using System.Net.Http.Json;

namespace DealWise.IntegrationTests.Accounts;

public sealed class RegistrationTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory factory;

    public RegistrationTests(TestApiFactory factory) => this.factory = factory;

    [Theory]
    [InlineData("invalid", "560001", HttpStatusCode.BadRequest)]
    [InlineData("sample@example.invalid", "12345", HttpStatusCode.BadRequest)]
    [InlineData("sample@example.invalid", "000001", HttpStatusCode.BadRequest)]
    [InlineData("sample@example.invalid", "560001", HttpStatusCode.ServiceUnavailable)]
    public async Task Invalid_or_unconfigured_requests_fail_safely(string email, string pin, HttpStatusCode expected)
    {
        using var client = factory.CreateClient();
        var request = RegistrationChecks.Sample(email, pin);
        using var response = await client.PostAsJsonAsync("/api/v1/auth/register", request);
        Assert.Equal(expected, response.StatusCode);
        Assert.DoesNotContain(request.Password, await response.Content.ReadAsStringAsync());
    }
}
