using DealWise.Domain.Shared;

namespace DealWise.Domain.Accounts;

public sealed class PostalOffice : BaseEntity
{
    public string? ExternalOfficeId { get; init; }
    public required string PostalCode { get; init; }
    public required string OfficeName { get; init; }
    public string? OfficeType { get; init; }
    public string? Locality { get; init; }
    public string? City { get; init; }
    public string? District { get; init; }
    public required string State { get; init; }
    public bool IsActive { get; init; } = true;
    public required string Source { get; init; }
    public required DateTime ImportedAt { get; init; }
}
