using System.Net;
using System.Net.Http.Json;
using DealWise.Application.Lists;
using DealWise.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MySql.Data.MySqlClient;

namespace DealWise.IntegrationTests.Accounts;

internal static class ListChecks
{
    private const string Route = "/api/v1/lists";

    internal static async Task VerifyApiAsync(WebApplicationFactory<Program> app, string jwt)
    {
        using var client = app.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(Route)).StatusCode);
        client.DefaultRequestHeaders.Authorization = new("Bearer", jwt);
        Assert.Empty((await client.GetFromJsonAsync<ListSummary[]>(Route))!);
        foreach (var bad in new[]
        {
            new ListInput("  ", null), new ListInput("A", 0), new ListInput("A", 0.6m), new ListInput("A", 1.234m),
            new ListInput("--", null), new ListInput(new string('a', 81), null)
        })
            Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync(Route, bad)).StatusCode);
        using var created = await client.PostAsJsonAsync(Route, new ListInput(" Festival ", 50000));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var list = Assert.Single((await client.GetFromJsonAsync<ListSummary[]>(Route))!);
        Assert.Equal(("Festival", 50000m, 0), (list.Name, list.Budget, list.Items));
        var route = $"{Route}/{list.Id}";

        await using var scope = app.Services.CreateAsyncScope();
        var phone = await ProductChecks.PhoneAsync(scope.ServiceProvider);
        await VerifyItemsAsync(client, route, phone);
        await VerifyPlanAsync(client, route);
        await VerifyOwnerAsync(app, list.Id, phone);

        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync(route)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(route)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(route + "/plan")).StatusCode);
    }

    private static async Task VerifyItemsAsync(HttpClient client, string route, Guid phone)
    {
        var items = route + "/items";
        Assert.Equal(HttpStatusCode.NoContent,
            (await client.PostAsJsonAsync(items, new ItemInput(phone, 1))).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,
            (await client.PostAsJsonAsync(items, new ItemInput(phone, 1))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,
            (await client.PostAsJsonAsync(items, new ItemInput(Guid.NewGuid(), 1))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,
            (await client.PutAsJsonAsync($"{items}/{phone}", new QuantityInput(11))).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent,
            (await client.PutAsJsonAsync($"{items}/{phone}", new QuantityInput(2))).StatusCode);
        Assert.Equal(2, Assert.Single((await client.GetFromJsonAsync<ListDetails>(route))!.Items).Quantity);
    }

    private static async Task VerifyPlanAsync(HttpClient client, string route)
    {
        // Two phones cost more than the budget, so the plan reports the smallest payment instead.
        var plan = (await client.GetFromJsonAsync<BasketView>(route + "/plan"))!;
        Assert.True(plan.IsExact);
        Assert.Equal(false, plan.Best!.WithinBudget);
        Assert.Empty(plan.Unpriced);
        await client.PutAsJsonAsync(route, new ListInput("Festival", null));
        plan = (await client.GetFromJsonAsync<BasketView>(route + "/plan"))!;
        Assert.Equal(true, plan.Best!.WithinBudget);
        Assert.Equal(plan.Best.Payable, plan.Orders.Sum(o => o.Payable));
        Assert.True(plan.Best.Effective <= plan.OneStore!.Effective);
    }

    private static async Task VerifyOwnerAsync(WebApplicationFactory<Program> app, Guid list, Guid phone)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var store = scope.ServiceProvider.GetRequiredService<IListStore>();
        const long other = long.MaxValue;
        Assert.Empty(await store.ListAsync(other, default));
        Assert.Null(await store.ReadAsync(other, list, default));
        Assert.False(await store.DeleteAsync(other, list, default));
        Assert.False(await store.RemoveItemAsync(other, list, phone, default));
        Assert.Equal(ListResult.Missing, await store.UpdateAsync(other, list, new ListInput("Taken", null), default));
        Assert.Equal(ListResult.Missing, await store.AddItemAsync(other, list, new ItemInput(phone, 1), default));
        Assert.Equal(ListResult.Missing, await store.ChangeItemAsync(other, list, phone, 3, default));
        var db = scope.ServiceProvider.GetRequiredService<DealWiseDbContext>();
        foreach (var sql in new[]
        {
            "UPDATE shopping_list_items SET quantity=0", "UPDATE shopping_lists SET budget_amount=0"
        })
            Assert.Equal(3819, (await Assert.ThrowsAsync<MySqlException>(
                () => db.Database.ExecuteSqlRawAsync(sql))).Number);
    }
}
