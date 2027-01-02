using DealWise.Domain.Shared;

namespace DealWise.Domain.Benefits;

// A missing conversion keeps points visible without turning them into money.
public sealed class RewardProgram(long bankId, string code, string name, decimal? inrPerPoint,
    string sourceUrl, DateTime? verifiedAt) : AuditableEntity
{
    public long BankId { get; private set; } = bankId;
    public string Code { get; private set; } = code;
    public string Name { get; private set; } = name;
    public decimal? InrPerPoint { get; private set; } = inrPerPoint;
    public string SourceUrl { get; private set; } = sourceUrl;
    public DateTime? VerifiedAt { get; private set; } = verifiedAt;
}
