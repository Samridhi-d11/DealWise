using System.Net;
using System.Net.Http.Json;
using DealWise.Application.Memberships;
using DealWise.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DealWise.IntegrationTests.Accounts;

internal static class MembershipApiChecks
{
    private const string Route = "/api/v1/memberships";
    private const string Prime = Route + "/AMAZON/PRIME";

    internal static async Task VerifyAsync(WebApplicationFactory<Program> app, string jwt)
    {
        using var client = app.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(Route)).StatusCode);
        client.DefaultRequestHeaders.Authorization = new("Bearer", jwt);
        await using var scope = app.Services.CreateAsyncScope();
        var store = scope.ServiceProvider.GetRequiredService<IMembershipStore>();
        Assert.Equal(8, (await store.ListAsync(long.MaxValue, default)).Length);
        var plans = await client.GetFromJsonAsync<MembershipOption[]>(Route);
        Assert.Equal(8, plans!.Length);
        Assert.Equal(7, plans.DistinctBy(p => p.MerchantCode).Count());
        Assert.All(plans, p => Assert.False(p.Saved));
        var request = new AddMembership("AMAZON", "PRIME", new DateOnly(2000, 1, 1));
        var wrong = request with { MerchantCode = "FLIPKART" };
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync(Route, wrong)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsJsonAsync(Route, request)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync(Route, request)).StatusCode);
        Assert.False((await SavedAsync(client)).Active);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PutAsJsonAsync(Prime, new { })).StatusCode);
        var renewal = new UpdateMembership(null);
        Assert.Equal(HttpStatusCode.NoContent, (await client.PutAsJsonAsync(Prime, renewal)).StatusCode);
        Assert.True((await SavedAsync(client)).Active);

        Assert.DoesNotContain(await store.ListAsync(long.MaxValue, default), p => p.Saved);
        Assert.Equal(MembershipResult.Missing, await store.SaveAsync(long.MaxValue, request, true, default));
        Assert.False(await store.RemoveAsync(long.MaxValue, "AMAZON", "PRIME", default));

        var db = scope.ServiceProvider.GetRequiredService<DealWiseDbContext>();
        await db.Database.ExecuteSqlRawAsync("UPDATE membership_plans SET is_active=0 WHERE code='PRIME'");
        var retired = await SavedAsync(client);
        Assert.False(retired.Available);
        Assert.False(retired.Active);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PutAsJsonAsync(Prime, renewal)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync(Prime)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync(Prime)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync(Route, request)).StatusCode);
    }

    private static async Task<MembershipOption> SavedAsync(HttpClient client) =>
        Assert.Single((await client.GetFromJsonAsync<MembershipOption[]>(Route))!, p => p.Saved);
}
