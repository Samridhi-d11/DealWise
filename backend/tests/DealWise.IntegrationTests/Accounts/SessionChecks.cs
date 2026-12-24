using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DealWise.Application.Accounts;
using Microsoft.AspNetCore.Mvc.Testing;

namespace DealWise.IntegrationTests.Accounts;

internal static class SessionChecks
{
    private const string Api = "/api/v1/auth/";

    internal static async Task VerifyAsync(WebApplicationFactory<Program> app, RegistrationRequest account)
    {
        using var client = app.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });
        using var anonymous = await client.GetAsync(Api + "me");
        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        using var denied = await client.PostAsync(Api + "refresh", null);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        client.DefaultRequestHeaders.Add("X-DealWise", "1");
        var credentials = new LoginRequest { Email = account.Email, Password = account.Password };
        using var login = await client.PostAsJsonAsync(Api + "login", credentials);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var cookie = Cookie(login, false);
        var jwt = await ReadTokenAsync(login);
        await CardApiChecks.VerifyAsync(app, jwt);
        await BenefitChecks.VerifyApiAsync(app, jwt);
        await ProductChecks.VerifyApiAsync(app, jwt);
        await SavingsChecks.VerifyApiAsync(app, jwt);
        await ListChecks.VerifyApiAsync(app, jwt);
        await SavedChecks.VerifyApiAsync(app, jwt);
        await HistoryChecks.VerifyApiAsync(app, jwt);
        await MembershipApiChecks.VerifyAsync(app, jwt);
        Assert.Equal(HttpStatusCode.OK, await ProfileAsync(client, jwt));

        using var refreshed = await SendAsync(client, "refresh", cookie);
        Assert.Equal(HttpStatusCode.OK, refreshed.StatusCode);
        var rotated = Cookie(refreshed, false);
        Assert.False(cookie == rotated);
        Assert.Equal(HttpStatusCode.OK, await ProfileAsync(client, await ReadTokenAsync(refreshed)));
        using var replay = await SendAsync(client, "refresh", cookie);
        Assert.Equal(HttpStatusCode.Unauthorized, replay.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, await ProfileAsync(client, jwt));

        using var remembered = await client.PostAsJsonAsync(Api + "login",
            new { account.Email, account.Password, RememberMe = true });
        var persistent = Cookie(remembered, true);
        var second = await ReadTokenAsync(remembered);
        using var logout = await SendAsync(client, "logout", persistent);
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        var cleared = logout.Headers.GetValues("Set-Cookie").Single().Split(';')[0].Split('=', 2);
        Assert.Equal("dw.refresh", cleared[0]);
        Assert.Empty(cleared[1]);
        using var repeated = await client.PostAsync(Api + "logout", null);
        Assert.Equal(HttpStatusCode.NoContent, repeated.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, await ProfileAsync(client, second));
        using var expired = await SendAsync(client, "refresh", persistent);
        Assert.Equal(HttpStatusCode.Unauthorized, expired.StatusCode);

        for (var i = 0; i < 5; i++)
        {
            using var failed = await client.PostAsJsonAsync(Api + "login",
                new { account.Email, Password = Guid.NewGuid().ToString() });
            Assert.Equal(HttpStatusCode.Unauthorized, failed.StatusCode);
        }
        using var locked = await client.PostAsJsonAsync(Api + "login", credentials);
        Assert.Equal(HttpStatusCode.Unauthorized, locked.StatusCode);
    }

    private static string Cookie(HttpResponseMessage response, bool persistent)
    {
        var value = response.Headers.GetValues("Set-Cookie").Single();
        Assert.True(value.Contains("httponly", StringComparison.OrdinalIgnoreCase));
        Assert.True(value.Contains("samesite=strict", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(persistent, value.Contains("expires=", StringComparison.OrdinalIgnoreCase));
        return value.Split(';')[0];
    }

    private static async Task<string> ReadTokenAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
        return body!["accessToken"];
    }

    private static async Task<HttpStatusCode> ProfileAsync(HttpClient client, string token)
    {
        using var message = new HttpRequestMessage(HttpMethod.Get, Api + "me");
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var profile = await client.SendAsync(message);
        return profile.StatusCode;
    }

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, string path, string cookie)
    {
        using var message = new HttpRequestMessage(HttpMethod.Post, Api + path);
        message.Headers.Add("Cookie", cookie);
        return await client.SendAsync(message);
    }
}
