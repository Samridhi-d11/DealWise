using DealWise.Application.Accounts;
using Xunit;

namespace DealWise.UnitTests;

public class FullNameTests
{
    [Theory]
    [InlineData("12345", false)]
    [InlineData("R2 D2", true)]
    [InlineData("सम्रिधि", true)]
    public void Profile_name_needs_a_letter(string name, bool valid) =>
        Assert.Equal(valid, new UpdateProfileValidator().Validate(new UpdateProfileRequest { FullName = name }).IsValid);
}
