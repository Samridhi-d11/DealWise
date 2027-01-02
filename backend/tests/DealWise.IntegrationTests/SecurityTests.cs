using System.Net;
using System.Net.Http.Json;
using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.RateLimiting;

namespace DealWise.IntegrationTests;

public sealed class SecurityTests
{
    [Theory]
    [InlineData("/api/v1/health")]
    [InlineData("/api/v1/lists")]
    [InlineData("/missing")]
    public async Task Every_response_carries_security_headers(string path)
    {
        await using var app = new TestApiFactory();
        using var response = await app.CreateClient().GetAsync(path);
        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Equal("DENY", response.Headers.GetValues("X-Frame-Options").Single());
        Assert.Equal("no-referrer", response.Headers.GetValues("Referrer-Policy").Single());
        Assert.Contains("default-src 'none'", response.Headers.GetValues("Content-Security-Policy").Single());
    }

    [Fact]
    public async Task Repeated_sign_in_attempts_are_slowed_down()
    {
        await using var app = new TestApiFactory();
        using var client = app.CreateClient();
        for (var i = 0; i < 30; i++)
            Assert.NotEqual(HttpStatusCode.TooManyRequests,
                (await client.PostAsJsonAsync("/api/v1/auth/login", new { })).StatusCode);
        using var limited = await client.PostAsJsonAsync("/api/v1/auth/login", new { });
        Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
        Assert.True(limited.Headers.Contains("Retry-After"));
    }

    // A new endpoint must be added here on purpose before it can be public.
    [Fact]
    public void Only_named_endpoints_are_public_and_the_rest_are_rate_limited()
    {
        string[] anonymous = ["Auth.Register", "Health.Get", "PostalCodes.Get", "Session.Login", "Session.Logout",
            "Session.Refresh"];
        var actions = typeof(Program).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(ControllerBase)))
            .SelectMany(t => t.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly))
            .Where(m => m.GetCustomAttributes<HttpMethodAttribute>().Any()).ToArray();
        static bool Has<T>(MethodInfo m) where T : Attribute =>
            m.GetCustomAttribute<T>() is not null || m.DeclaringType!.GetCustomAttribute<T>() is not null;
        static string Name(MethodInfo m) =>
            m.DeclaringType!.Name.Replace("Controller", "", StringComparison.Ordinal) + "." + m.Name;
        Assert.Equal(anonymous, actions.Where(m => !Has<AuthorizeAttribute>(m)).Select(Name)
            .Order(StringComparer.Ordinal));
        string[] unlimited = ["Health.Get", "Session.Logout", "Session.Me"];
        Assert.Equal(unlimited, actions.Where(m => !Has<EnableRateLimitingAttribute>(m)).Select(Name)
            .Order(StringComparer.Ordinal));
    }
}
