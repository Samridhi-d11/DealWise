using DealWise.Domain.Shared;

namespace DealWise.Domain.Accounts;

public sealed class UserAddress : AuditableEntity
{
    public Guid PublicId { get; private set; } = Guid.NewGuid();
    public required long UserId { get; init; }
    public required AddressType AddressType { get; init; }
    public string? CustomLabel { get; init; }
    public required string AddressLine1 { get; init; }
    public string? AddressLine2 { get; init; }
    public string? AddressLine3 { get; init; }
    public string? AddressLine4 { get; init; }
    public required string City { get; init; }
    public string? District { get; init; }
    public required string State { get; init; }
    public required string PostalCode { get; init; }
    public bool IsDefault { get; init; }
}
