using System.Globalization;
using System.Security.Claims;
using DealWise.Application.Addresses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DealWise.Api.Controllers;

[ApiController, Authorize, Route("api/v1/addresses")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AddressesController : ControllerBase
{
    private long Owner => long.Parse(User.FindFirstValue("sub")!, CultureInfo.InvariantCulture);

    [HttpGet, EnableRateLimiting("address-read")]
    public async Task<ActionResult<AddressResponse[]>> List([FromServices] IAddressQueries queries,
        CancellationToken token) => Ok(await queries.ListAsync(Owner, token));

    [HttpPost, EnableRateLimiting("address-add")]
    [ProducesResponseType<AddressResponse>(201)]
    public async Task<IActionResult> Add(CreateAddressRequest request, [FromServices] CreateAddress create,
        CancellationToken token) => Result(await create.ExecuteAsync(Owner, request, token));

    [HttpPut("{id:guid}"), EnableRateLimiting("address-edit")]
    [ProducesResponseType<AddressResponse>(200)]
    public async Task<IActionResult> Edit(Guid id, UpdateAddressRequest request,
        [FromServices] UpdateAddress update, CancellationToken token) =>
        Result(await update.ExecuteAsync(Owner, id, request, token));

    [HttpPatch("{id:guid}/default"), EnableRateLimiting("address-default")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> MakeDefault(Guid id, [FromServices] SetDefaultAddress select,
        CancellationToken token) => Result(await select.ExecuteAsync(Owner, id, token));

    [HttpDelete("{id:guid}"), EnableRateLimiting("address-remove")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Remove(Guid id, [FromQuery] Guid? replacementId,
        [FromServices] DeleteAddress delete, CancellationToken token) =>
        Result(await delete.ExecuteAsync(Owner, id, replacementId, token));

    private IActionResult Result(AddressChange change)
    {
        if (change.Error is { } code)
        {
            var (status, title) = code switch
            {
                "ADDRESS_NOT_FOUND" => (404, "Address not found."),
                "INVALID_REPLACEMENT" => (400, "Choose a different replacement address."),
                "DUPLICATE_ADDRESS" => (409, "This address is already saved in your account."),
                "DEFAULT_REPLACEMENT_REQUIRED" => (409, "Choose a new default address."),
                "LAST_ADDRESS" => (409, "Keep at least one saved address."),
                _ => (409, "Your addresses changed. Reload and try again.")
            };
            return Problem(statusCode: status, title: title,
                extensions: new Dictionary<string, object?> { ["code"] = code });
        }
        if (HttpMethods.IsDelete(Request.Method) || HttpMethods.IsPatch(Request.Method)) return NoContent();
        return StatusCode(change.Add ? 201 : 200, AddressResponse.From(change.Saved!));
    }
}
