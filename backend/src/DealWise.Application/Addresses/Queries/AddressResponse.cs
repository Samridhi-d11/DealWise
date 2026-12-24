using DealWise.Domain.Accounts;

namespace DealWise.Application.Addresses;

public sealed record AddressResponse(Guid PublicId, bool IsDefault,
    AddressType AddressType, string AddressLine1, string City, string State, string PostalCode,
    string? AddressLine2 = null, string? AddressLine3 = null, string? AddressLine4 = null,
    string? District = null, string? CustomLabel = null)
{
    public static AddressResponse From(UserAddress a) =>
        new(a.PublicId, a.IsDefault, a.AddressType, a.AddressLine1, a.City, a.State, a.PostalCode,
            a.AddressLine2, a.AddressLine3, a.AddressLine4, a.District, a.CustomLabel);
}
