using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DealWise.Application.Accounts;
using Microsoft.AspNetCore.Mvc.Testing;

namespace DealWise.IntegrationTests.Accounts;

internal static class ProfileChecks
{
    private const string Profile = "/api/v1/profile";
    private const string Auth = "/api/v1/auth/";
    private const string Password = Auth + "change-password";

    internal static async Task VerifyAsync(WebApplicationFactory<Program> app)
    {
        using var first = Client(app);
        using var second = Client(app);
        using var other = Client(app);
        var owner = RegistrationChecks.Sample("owner@example.invalid", "560001");
        var neighbor = RegistrationChecks.Sample("neighbor@example.invalid", "560001");
        using var anonymous = await first.PatchAsJsonAsync(Profile, new { FullName = "Example" });
        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        await RegisterAsync(first, owner);
        await RegisterAsync(other, neighbor);
        await LoginAsync(first, owner.Email, owner.Password);
        await LoginAsync(second, owner.Email, owner.Password);
        await LoginAsync(other, neighbor.Email, neighbor.Password);
        await AddressChecks.VerifyAsync(first, other, app.Services);
        await CheckEditsAsync(first, second, owner);
        await CheckPasswordAsync(first, second, owner);
        var unchanged = await other.GetFromJsonAsync<AccountProfile>(Auth + "me");
        Assert.Equal(neighbor.FullName, unchanged!.FullName);
        Assert.Equal(neighbor.Mobile, unchanged.Mobile);
    }

    private static HttpClient Client(WebApplicationFactory<Program> app)
    {
        var client = app.CreateClient();
        client.DefaultRequestHeaders.Add("X-DealWise", "1");
        return client;
    }

    private static async Task RegisterAsync(HttpClient client, RegistrationRequest account)
    {
        using var created = await client.PostAsJsonAsync(Auth + "register", account);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
    }

    private static async Task LoginAsync(HttpClient client, string email, string password)
    {
        using var login = await client.PostAsJsonAsync(Auth + "login", new { email, password });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var body = await login.Content.ReadFromJsonAsync<Dictionary<string, string>>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body!["accessToken"]);
    }

    private static async Task CheckEditsAsync(HttpClient first, HttpClient second, RegistrationRequest owner)
    {
        using var invalid = await first.PatchAsJsonAsync(Profile, new { Mobile = "123", FullName = " " });
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        using var forbidden = await first.PatchAsJsonAsync(Profile, new { UserId = 1, Email = "fake@example.invalid" });
        Assert.Equal(HttpStatusCode.BadRequest, forbidden.StatusCode);
        using var edit = await first.PatchAsJsonAsync(Profile, new { FullName = " New Name ", Mobile = "8000000000" });
        Assert.Equal(HttpStatusCode.OK, edit.StatusCode);
        var profile = await second.GetFromJsonAsync<AccountProfile>(Auth + "me");
        Assert.Equal(new AccountProfile("New Name", owner.Email, "8000000000"), profile);
    }

    private static async Task CheckPasswordAsync(HttpClient first, HttpClient second, RegistrationRequest owner)
    {
        var currentPassword = owner.Password;
        var newPassword = Guid.NewGuid().ToString("N") + "Aa1!";
        using var reused = await first.PostAsJsonAsync(Password,
            new { currentPassword, newPassword = currentPassword });
        Assert.Equal(HttpStatusCode.BadRequest, reused.StatusCode);
        using var weak = await first.PostAsJsonAsync(Password, new { currentPassword, newPassword = "short" });
        Assert.Equal(HttpStatusCode.BadRequest, weak.StatusCode);
        using var wrong = await first.PostAsJsonAsync(Password,
            new { currentPassword = Guid.NewGuid().ToString(), newPassword });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        using var change = await first.PostAsJsonAsync(Password, new { currentPassword, newPassword });
        Assert.Equal(HttpStatusCode.NoContent, change.StatusCode);
        foreach (var client in new[] { first, second })
        {
            using var me = await client.GetAsync(Auth + "me");
            Assert.Equal(HttpStatusCode.Unauthorized, me.StatusCode);
            using var refresh = await client.PostAsync(Auth + "refresh", null);
            Assert.Equal(HttpStatusCode.Unauthorized, refresh.StatusCode);
        }
        using var previous = await first.PostAsJsonAsync(Auth + "login", new { owner.Email, owner.Password });
        Assert.Equal(HttpStatusCode.Unauthorized, previous.StatusCode);
        await LoginAsync(first, owner.Email, newPassword);
    }
}
