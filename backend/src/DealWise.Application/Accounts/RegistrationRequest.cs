using DealWise.Application.Addresses;
using DealWise.Domain.Accounts;

namespace DealWise.Application.Accounts;

public sealed class RegistrationRequest : IAddressFields
{
    public required string FullName { get; init; }
    public required string Email { get; init; }
    public required string Mobile { get; init; }
    public required string Password { get; init; }
    public required string AddressLine1 { get; init; }
    public string? AddressLine2 { get; init; }
    public string? AddressLine3 { get; init; }
    public string? AddressLine4 { get; init; }
    public required string City { get; init; }
    public required string State { get; init; }
    public required string PostalCode { get; init; }
    public required AddressType AddressType { get; init; }
}
