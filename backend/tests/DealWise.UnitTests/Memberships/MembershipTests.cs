using DealWise.Domain.Memberships;

namespace DealWise.UnitTests.Memberships;

public sealed class MembershipTests
{
    [Fact]
    public void Expiry_includes_the_whole_last_day_in_India()
    {
        var end = new DateOnly(2028, 2, 29);
        var item = new UserMembership(1, 1, end);
        var midnight = new DateTimeOffset(2028, 2, 29, 18, 30, 0, TimeSpan.Zero);
        Assert.True(item.IsActiveOn(UserMembership.IndiaDate(midnight.AddTicks(-1))));
        Assert.False(item.IsActiveOn(UserMembership.IndiaDate(midnight)));
        item.UpdateExpiry(null);
        Assert.True(item.IsActiveOn(end.AddYears(1)));
    }
}
