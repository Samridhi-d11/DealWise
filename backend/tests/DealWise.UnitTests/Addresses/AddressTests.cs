using DealWise.Application.Addresses;
using DealWise.Domain.Accounts;
using Xunit;

namespace DealWise.UnitTests.Addresses;

public sealed class AddressTests
{
    private static AddressDetails Sample => new(AddressType.Home, "House 12", "Test", "State", "560001");

    [Theory]
    [InlineData(" HOUSE   12, ", true)]
    [InlineData("House 12A", false)]
    [InlineData("House 1/2", false)]
    [InlineData("House 1-2", false)]
    [InlineData("House 1.2", false)]
    public void CompareLocation(string line, bool same)
    {
        var a = new UserAddress(1, Sample with { AddressLine2 = "Tower A" });
        var b = new UserAddress(1, Sample with { AddressLine1 = line + " tower a", District = "Optional" });
        Assert.Equal(same, AddressNormalizer.SameLocation(a, b));
    }

    [Fact]
    public void Editing_keeps_identity_and_default_and_clears_unused_labels()
    {
        var row = new UserAddress(1, Sample with { AddressType = AddressType.Other, CustomLabel = " My  place " },
            true);
        var id = row.PublicId;
        Assert.Equal("My place", row.CustomLabel);
        row.UpdateDetails(Sample with { CustomLabel = "Ignored" });
        Assert.Null(row.CustomLabel);
        Assert.Equal(id, row.PublicId);
        Assert.True(row.IsDefault);
        Assert.Equal(1, row.UserId);
    }

    [Theory]
    [InlineData(200, 50, "560001", true)]
    [InlineData(201, 50, "560001", false)]
    [InlineData(200, 51, "560001", false)]
    [InlineData(200, 50, "012345", false)]
    public void Check_limits(int line, int label, string pin, bool valid)
    {
        var input = new CreateAddressRequest
        {
            AddressType = AddressType.Other, CustomLabel = new string('क', label),
            AddressLine1 = new string('x', line), City = "City", State = "Kerala", PostalCode = pin
        };
        Assert.Equal(valid, new CreateAddressValidator().Validate(input).IsValid);
    }
}
