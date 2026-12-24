using DealWise.Domain.Shared;

namespace DealWise.Domain.Memberships;

public sealed class UserMembership(long userId, long membershipPlanId, DateOnly? expiresOn) : AuditableEntity
{
    public long UserId { get; private set; } = userId;
    public long MembershipPlanId { get; private set; } = membershipPlanId;
    public DateOnly? ExpiresOn { get; private set; } = expiresOn;

    public void UpdateExpiry(DateOnly? expiry) => ExpiresOn = expiry;

    public bool IsActiveOn(DateOnly today) => ExpiresOn is null || ExpiresOn >= today;

    public static DateOnly IndiaDate(DateTimeOffset instant) =>
        DateOnly.FromDateTime(instant.ToOffset(TimeSpan.FromMinutes(330)).DateTime);
}
