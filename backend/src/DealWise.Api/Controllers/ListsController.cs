using System.Globalization;
using System.Security.Claims;
using DealWise.Application.Lists;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DealWise.Api.Controllers;

[ApiController, Authorize, Route("api/v1/lists")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ListsController(IListStore store) : ControllerBase
{
    private long Owner => long.Parse(User.FindFirstValue("sub")!, CultureInfo.InvariantCulture);

    [HttpGet, EnableRateLimiting("lists-read")]
    public Task<ListSummary[]> List(CancellationToken token) => store.ListAsync(Owner, token);

    [HttpGet("{id:guid}"), EnableRateLimiting("lists-read")]
    public async Task<ActionResult<ListDetails>> Read(Guid id, CancellationToken token) =>
        await store.ReadAsync(Owner, id, token) is { } list ? list : NotFound();

    [HttpGet("{id:guid}/plan"), EnableRateLimiting("lists-plan")]
    public async Task<ActionResult<BasketView>> Plan(Guid id, [FromServices] PlanBasket basket, CancellationToken token) =>
        await basket.ExecuteAsync(Owner, id, token) is { } plan ? plan : NotFound();

    [HttpPost, EnableRateLimiting("lists-write")]
    public async Task<IActionResult> Create(ListInput input, CancellationToken token) =>
        await store.CreateAsync(Owner, input, token) is { } id
            ? CreatedAtAction(nameof(Read), new { id }, new { id })
            : Problem(statusCode: 409, title: "You can keep up to 20 lists.");

    [HttpPut("{id:guid}"), EnableRateLimiting("lists-write")]
    public async Task<IActionResult> Update(Guid id, ListInput input, CancellationToken token) =>
        Result(await store.UpdateAsync(Owner, id, input, token));

    [HttpDelete("{id:guid}"), EnableRateLimiting("lists-write")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken token) =>
        await store.DeleteAsync(Owner, id, token) ? NoContent() : NotFound();

    [HttpPost("{id:guid}/items"), EnableRateLimiting("lists-write")]
    public async Task<IActionResult> AddItem(Guid id, ItemInput input, CancellationToken token) =>
        Result(await store.AddItemAsync(Owner, id, input, token));

    [HttpPut("{id:guid}/items/{variant:guid}"), EnableRateLimiting("lists-write")]
    public async Task<IActionResult> ChangeItem(Guid id, Guid variant, QuantityInput input, CancellationToken token) =>
        Result(await store.ChangeItemAsync(Owner, id, variant, input.Quantity, token));

    [HttpDelete("{id:guid}/items/{variant:guid}"), EnableRateLimiting("lists-write")]
    public async Task<IActionResult> RemoveItem(Guid id, Guid variant, CancellationToken token) =>
        await store.RemoveItemAsync(Owner, id, variant, token) ? NoContent() : NotFound();

    private IActionResult Result(ListResult result) => result switch
    {
        ListResult.Saved => NoContent(),
        ListResult.Missing => NotFound(),
        ListResult.UnknownProduct => Problem(statusCode: 400, title: "Search for the product again."),
        ListResult.Duplicate => Fail("list_duplicate", "Already on this list."),
        _ => Fail("list_full", "A list holds up to 20 products.")
    };

    private ObjectResult Fail(string code, string title) =>
        Problem(statusCode: 409, title: title, extensions: new Dictionary<string, object?> { ["code"] = code });
}
