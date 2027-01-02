using DealWise.Domain.Shared;

namespace DealWise.Domain.Memberships;

public sealed class MembershipPlan(long merchantId, string code, string name) : AuditableEntity
{
    public long MerchantId { get; private set; } = merchantId;
    public string Code { get; private set; } = code;
    public string Name { get; private set; } = name;
    public bool IsActive { get; private set; } = true;
}
