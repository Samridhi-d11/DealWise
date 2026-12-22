using System.Text.Json.Serialization;
using DealWise.Domain.Accounts;

namespace DealWise.Application.Addresses;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public record UpdateAddressRequest : IAddressFields
{
    public required AddressType AddressType { get; init; }
    public required string AddressLine1 { get; init; }
    public required string City { get; init; }
    public required string State { get; init; }
    public required string PostalCode { get; init; }
    public string? AddressLine2 { get; init; }
    public string? AddressLine3 { get; init; }
    public string? AddressLine4 { get; init; }
    public string? District { get; init; }
    public string? CustomLabel { get; init; }

    public AddressDetails Details() => new(AddressType, AddressLine1, City, State, PostalCode,
        AddressLine2, AddressLine3, AddressLine4, District, CustomLabel);
}
