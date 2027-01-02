namespace DealWise.Application.Addresses;

public sealed class SetDefaultAddress(IAddressStore store)
{
    public Task<AddressChange> ExecuteAsync(long owner, Guid id, CancellationToken token) =>
        store.WriteAsync(owner, rows =>
        {
            var target = rows.SingleOrDefault(a => a.PublicId == id);
            return target is null
                ? AddressChange.Missing : new AddressChange(Saved: target, Promote: !target.IsDefault);
        }, token);
}
