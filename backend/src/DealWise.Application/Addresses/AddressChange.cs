using DealWise.Domain.Accounts;

namespace DealWise.Application.Addresses;

public sealed record AddressChange(UserAddress? Saved = null, bool Add = false, bool Promote = false,
    UserAddress? Remove = null, string? Error = null)
{
    public static AddressChange Missing => new(Error: "ADDRESS_NOT_FOUND");
    public static AddressChange Duplicate => new(Error: "DUPLICATE_ADDRESS");
}
