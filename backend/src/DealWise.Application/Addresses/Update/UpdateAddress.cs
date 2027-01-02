using DealWise.Domain.Accounts;
using FluentValidation;

namespace DealWise.Application.Addresses;

public sealed class UpdateAddress(IAddressStore store, IValidator<UpdateAddressRequest> validator)
{
    public async Task<AddressChange> ExecuteAsync(long owner, Guid id, UpdateAddressRequest request,
        CancellationToken token)
    {
        await validator.ValidateAndThrowAsync(request, token);
        return await store.WriteAsync(owner, rows =>
        {
            var target = rows.SingleOrDefault(a => a.PublicId == id);
            if (target is null) return AddressChange.Missing;
            target.UpdateDetails(request.Details());
            if (rows.Any(a => a != target && AddressNormalizer.SameLocation(a, target)))
                return AddressChange.Duplicate;
            return new AddressChange(Saved: target);
        }, token);
    }
}
