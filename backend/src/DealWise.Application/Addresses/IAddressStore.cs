using DealWise.Domain.Accounts;

namespace DealWise.Application.Addresses;

public interface IAddressStore
{
    Task<AddressChange> WriteAsync(long owner, Func<IReadOnlyList<UserAddress>, AddressChange> decide,
        CancellationToken token);
}
