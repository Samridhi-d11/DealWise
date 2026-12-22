using DealWise.Domain.Accounts;
using FluentValidation;

namespace DealWise.Application.Addresses;

public sealed class CreateAddress(IAddressStore store, IValidator<CreateAddressRequest> validator)
{
    public async Task<AddressChange> ExecuteAsync(long owner, CreateAddressRequest request, CancellationToken token)
    {
        await validator.ValidateAndThrowAsync(request, token);
        var address = new UserAddress(owner, request.Details());
        return await store.WriteAsync(owner, rows =>
        {
            if (rows.Any(a => AddressNormalizer.SameLocation(a, address))) return AddressChange.Duplicate;
            return new AddressChange(Saved: address, Add: true, Promote: request.MakeDefault || rows.Count == 0);
        }, token);
    }
}
