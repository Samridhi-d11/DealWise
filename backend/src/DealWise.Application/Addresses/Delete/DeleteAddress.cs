namespace DealWise.Application.Addresses;

public sealed class DeleteAddress(IAddressStore store)
{
    public Task<AddressChange> ExecuteAsync(long owner, Guid id, Guid? replacementId, CancellationToken token) =>
        store.WriteAsync(owner, rows =>
        {
            var target = rows.SingleOrDefault(a => a.PublicId == id);
            if (target is null) return AddressChange.Missing;
            if (rows.Count == 1) return new AddressChange(Error: "LAST_ADDRESS");
            if (replacementId == id) return new AddressChange(Error: "INVALID_REPLACEMENT");
            if (!target.IsDefault)
                return replacementId is null
                    ? new AddressChange(Remove: target) : new AddressChange(Error: "ADDRESS_CONFLICT");
            if (replacementId is null) return new AddressChange(Error: "DEFAULT_REPLACEMENT_REQUIRED");
            var next = rows.SingleOrDefault(a => a.PublicId == replacementId);
            return next is null ? AddressChange.Missing : new AddressChange(Saved: next, Promote: true, Remove: target);
        }, token);
}
