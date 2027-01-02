using DealWise.Domain.Accounts;

namespace DealWise.Application.Addresses;

public interface IAddressFields
{
    AddressType AddressType { get; }
    string AddressLine1 { get; }
    string City { get; }
    string State { get; }
    string PostalCode { get; }
    string? AddressLine2 { get; }
    string? AddressLine3 { get; }
    string? AddressLine4 { get; }
}
