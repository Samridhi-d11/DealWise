using System.Net;
using System.Net.Http.Json;
using DealWise.Application.Addresses;
using DealWise.Domain.Accounts;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DealWise.IntegrationTests.Accounts;

internal static class AddressChecks
{
    private const string Url = "/api/v1/addresses";

    private static async Task<AddressResponse[]> ListAsync(HttpClient client) =>
        (await client.GetFromJsonAsync<AddressResponse[]>(Url))!;

    private static Task<HttpResponseMessage> SelectAsync(HttpClient client, Guid id) =>
        client.PatchAsync($"{Url}/{id}/default", null);

    internal static async Task VerifyAsync(HttpClient client, HttpClient other, IServiceProvider services)
    {
        var home = Assert.Single(await ListAsync(client));
        var foreign = Assert.Single(await ListAsync(other));
        Assert.True(home.IsDefault);
        Assert.Equal(HttpStatusCode.Conflict, (await client.DeleteAsync($"{Url}/{home.PublicId}")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync(Url, new { userId = 8 })).StatusCode);
        var office = await CreateAsync(client);
        await TestOwnershipAsync(client, office, foreign);
        await TestRollbackAsync(client, services, office);
        await TestSelectionAsync(client, home, office);
        Assert.Equal(foreign, Assert.Single(await ListAsync(other)));
    }

    private static async Task<AddressResponse> CreateAsync(HttpClient client)
    {
        var request = new CreateAddressRequest
        {
            AddressType = AddressType.Other, AddressLine1 = "Test, Office", City = "City", State = "Delhi",
            CustomLabel = " My  Office ", PostalCode = "110001", MakeDefault = true
        };
        var results = await Task.WhenAll(client.PostAsJsonAsync(Url, request), client.PostAsJsonAsync(Url, request));
        Assert.Single(results, response => response.StatusCode == HttpStatusCode.Created);
        Assert.Single(results, response => response.StatusCode == HttpStatusCode.Conflict);
        var added = (await ListAsync(client))[0];
        Assert.True(added.IsDefault);
        Assert.Equal("My Office", added.CustomLabel);
        var duplicate = request with { AddressLine1 = "test", AddressLine2 = " OFFICE", MakeDefault = false };
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync(Url, duplicate)).StatusCode);
        return added;
    }

    private static async Task TestOwnershipAsync(HttpClient client, AddressResponse office, AddressResponse foreign)
    {
        var edit = new UpdateAddressRequest
        {
            AddressType = AddressType.Office, AddressLine1 = "New suite", City = "City",
            State = "State", PostalCode = "110001", CustomLabel = "Ignored"
        };
        var url = $"{Url}/{foreign.PublicId}";
        Assert.Equal(HttpStatusCode.NotFound, (await client.PutAsJsonAsync(url, edit)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await SelectAsync(client, foreign.PublicId)).StatusCode);
        var own = $"{Url}/{office.PublicId}";
        Assert.Equal(HttpStatusCode.NotFound,
            (await client.DeleteAsync($"{own}?replacementId={foreign.PublicId}")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await client.DeleteAsync(own)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,
            (await client.DeleteAsync($"{own}?replacementId={office.PublicId}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.PutAsJsonAsync(own, edit)).StatusCode);
        var updated = (await ListAsync(client))[0];
        Assert.Equal(edit.AddressLine1, updated.AddressLine1);
        Assert.Null(updated.CustomLabel);
        Assert.True(updated.IsDefault);
    }

    private static async Task TestRollbackAsync(HttpClient client, IServiceProvider services, AddressResponse before)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DealWiseDbContext>();
        var owner = await db.Set<UserAddress>().Where(a => a.PublicId == before.PublicId)
            .Select(a => a.UserId).SingleAsync();
        var store = scope.ServiceProvider.GetRequiredService<IAddressStore>();
        // Fail the insert after the old default has already been cleared inside the transaction.
        var bad = new UserAddress(owner, new AddressDetails(AddressType.Office, "Test", "City", "State", "012345"));
        await Assert.ThrowsAsync<DbUpdateException>(() => store.WriteAsync(owner,
            _ => new AddressChange(Saved: bad, Add: true, Promote: true), default));
        Assert.Equal(before.PublicId, (await ListAsync(client)).Single(a => a.IsDefault).PublicId);
    }

    private static async Task TestSelectionAsync(HttpClient client, AddressResponse home, AddressResponse office)
    {
        var results = await Task.WhenAll(SelectAsync(client, home.PublicId), SelectAsync(client, office.PublicId));
        Assert.All(results, response => Assert.Equal(HttpStatusCode.NoContent, response.StatusCode));
        Assert.Single(await ListAsync(client), a => a.IsDefault);
        Assert.Equal(HttpStatusCode.NoContent, (await SelectAsync(client, office.PublicId)).StatusCode);
        var delete = $"{Url}/{office.PublicId}?replacementId={home.PublicId}";
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync(delete)).StatusCode);
        Assert.Equal(home, Assert.Single(await ListAsync(client)));
        var added = await CreateAsync(client);
        var responses = await Task.WhenAll(client.DeleteAsync($"{Url}/{home.PublicId}"),
            client.DeleteAsync($"{Url}/{added.PublicId}?replacementId={home.PublicId}"));
        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.NoContent);
        Assert.True(Assert.Single(await ListAsync(client)).IsDefault);
    }
}
