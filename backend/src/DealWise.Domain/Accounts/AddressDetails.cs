namespace DealWise.Domain.Accounts;

public sealed record AddressDetails(
    AddressType AddressType, string AddressLine1, string City, string State, string PostalCode,
    string? AddressLine2 = null, string? AddressLine3 = null, string? AddressLine4 = null,
    string? District = null, string? CustomLabel = null);
