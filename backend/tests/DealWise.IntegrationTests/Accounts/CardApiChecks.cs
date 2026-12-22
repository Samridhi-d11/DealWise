using System.Net;
using System.Net.Http.Json;
using DealWise.Application.Cards;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace DealWise.IntegrationTests.Accounts;

internal static class CardApiChecks
{
    private const string Route = "/api/v1/cards";

    internal static async Task VerifyAsync(WebApplicationFactory<Program> app, string jwt)
    {
        using var client = app.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(Route)).StatusCode);
        client.DefaultRequestHeaders.Authorization = new("Bearer", jwt);
        var initial = await client.GetFromJsonAsync<CardCatalog>(Route);
        Assert.Equal(10, initial!.Products.Length);
        Assert.Empty(initial.Saved);
        var card = new CardInput("SBI", "GLOBAL_INTERNATIONAL", "VISA", "Daily");
        Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsJsonAsync(Route, card)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync(Route, card)).StatusCode);
        var saved = Assert.Single((await client.GetFromJsonAsync<CardCatalog>(Route))!.Saved);
        Assert.Equal("VISA", saved.NetworkCode);
        await VerifyOwnershipAsync(app, saved.PublicId, card);
        var path = $"{Route}/{saved.PublicId}";
        await RejectAsync(client, path, card with { NetworkCode = "OTHER" });
        await RejectAsync(client, path, card with { Nickname = "1234" });
        var edit = card with { NetworkCode = null, Nickname = "Travel" };
        Assert.Equal(HttpStatusCode.NoContent, (await client.PutAsJsonAsync(path, edit)).StatusCode);
        var updated = Assert.Single((await client.GetFromJsonAsync<CardCatalog>(Route))!.Saved);
        Assert.Null(updated.NetworkCode);
        Assert.Equal("Travel", updated.Nickname);
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync(path)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync(path)).StatusCode);
        Assert.Empty((await client.GetFromJsonAsync<CardCatalog>(Route))!.Saved);
    }

    private static async Task VerifyOwnershipAsync(WebApplicationFactory<Program> app, Guid id, CardInput card)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var store = scope.ServiceProvider.GetRequiredService<ICardStore>();
        const long otherOwner = long.MaxValue;
        Assert.Empty((await store.ReadAsync(otherOwner, default)).Saved);
        Assert.Equal(CardResult.Missing, await store.SaveAsync(otherOwner, id, card, default));
        Assert.False(await store.RemoveAsync(otherOwner, id, default));
    }

    private static async Task RejectAsync(HttpClient client, string path, CardInput input)
    {
        using var response = await client.PutAsJsonAsync(path, input);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
