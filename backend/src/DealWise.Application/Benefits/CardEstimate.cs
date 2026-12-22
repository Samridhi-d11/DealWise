namespace DealWise.Application.Benefits;

public sealed record RateEstimate(string Rate, decimal? Value, decimal? Points, bool Capped,
    decimal? Maximum, string? CapPeriod, string? Membership, string SourceUrl, DateTime VerifiedAt);

// WithMembership is a suggestion only. It is never part of the user's own estimate.
public sealed record CardEstimate(Guid PublicId, string Issuer, string Name, string Type, string? Nickname,
    string Status, RateEstimate? Estimate, RateEstimate? WithMembership);
