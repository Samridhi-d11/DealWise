namespace DealWise.Application.Memberships;

public sealed record MembershipOption(string MerchantCode, string Merchant, string PlanCode,
    string Plan, bool Available, bool Saved, DateOnly? ExpiresOn, bool Active);
