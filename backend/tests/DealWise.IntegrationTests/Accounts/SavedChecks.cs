using System.Net;
using System.Net.Http.Json;
using DealWise.Application.Saved;
using DealWise.Application.Search;
using DealWise.Domain.Saved;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace DealWise.IntegrationTests.Accounts;

internal static class SavedChecks
{
    private const string Wishlist = "/api/v1/wishlist";
    private const string History = "/api/v1/history";
    private const long Other = long.MaxValue;

    internal static async Task VerifyApiAsync(WebApplicationFactory<Program> app, string jwt)
    {
        using var client = app.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(Wishlist)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(History)).StatusCode);
        client.DefaultRequestHeaders.Authorization = new("Bearer", jwt);
        await using var scope = app.Services.CreateAsyncScope();
        await VerifyHistoryAsync(client, scope.ServiceProvider.GetRequiredService<IHistoryStore>());
        await VerifyWishlistAsync(client, scope.ServiceProvider.GetRequiredService<IWishlistStore>());
    }

    private static async Task VerifyHistoryAsync(HttpClient client, IHistoryStore store)
    {
        await client.DeleteAsync(History);
        await client.GetAsync("/api/v1/search?q=ASTER%20%20n5");
        await client.GetAsync("/api/v1/search?q=aster%20n5");
        await client.GetAsync("/api/v1/search?q=nothing%20like%20this");
        await client.GetAsync("/api/v1/search?q=aster%20n5%20me@example.invalid");
        var entry = Assert.Single((await client.GetFromJsonAsync<HistoryEntry[]>(History))!);
        Assert.Equal("aster n5", entry.Query);
        Assert.Empty(await store.ListAsync(Other, default));
        Assert.False(await store.RemoveAsync(Other, entry.Id, default));
        await store.ClearAsync(Other, default);
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"{History}/{entry.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync($"{History}/{entry.Id}")).StatusCode);
    }

    private static async Task VerifyWishlistAsync(HttpClient client, IWishlistStore store)
    {
        var found = await client.GetFromJsonAsync<SearchResult>("/api/v1/search?q=aster%20n5%20mint%2012gb%20ram%20256gb");
        var route = $"{Wishlist}/{found!.VariantId}";
        Assert.Equal(HttpStatusCode.NotFound, (await client.PutAsync($"{Wishlist}/{Guid.NewGuid()}", null)).StatusCode);
        for (var i = 0; i < 2; i++) Assert.Equal(HttpStatusCode.NoContent, (await client.PutAsync(route, null)).StatusCode);
        var saved = Assert.Single((await client.GetFromJsonAsync<WishlistEntry[]>(Wishlist))!);
        Assert.Equal((42048m, "Flipkart"), (saved.Total, saved.Merchant));
        Assert.Empty(await store.ListAsync(Other, default));
        Assert.False(await store.RemoveAsync(Other, saved.VariantId, default));
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync(route)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync(route)).StatusCode);
        await client.DeleteAsync(History);
        Assert.Empty((await client.GetFromJsonAsync<HistoryEntry[]>(History))!);
    }

    internal static async Task VerifyLimitAsync(IHistoryStore store, long owner)
    {
        for (var i = 0; i <= SearchRecord.Maximum; i++) await store.RecordAsync(owner, $"item {i}", default);
        var kept = await store.ListAsync(owner, default);
        Assert.Equal(SearchRecord.Maximum, kept.Length);
        Assert.DoesNotContain(kept, k => k.Query == "item 0");
        await store.ClearAsync(owner, default);
    }
}
