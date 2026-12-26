using System.ComponentModel.DataAnnotations;
using DealWise.Application.Accounts;
using DealWise.Application.Addresses;
using DealWise.Application.Lists;
using DealWise.Application.Validation;
using DealWise.Domain.Accounts;
using Xunit;

namespace DealWise.UnitTests;

public class FieldRuleTests
{
    private static RegistrationRequest Signup(string name = "Sample Shopper", string email = "shopper@example.invalid",
        string mobile = "9000000000", string password = "Sample#123", string line2 = "", string city = "Kochi",
        string state = "Kerala") => new()
    {
        FullName = name, Email = email, Mobile = mobile, Password = password, AddressLine1 = "12 Test Road",
        AddressLine2 = line2, City = city, State = state, PostalCode = "560001", AddressType = AddressType.Home
    };

    private static string[] Problems(RegistrationRequest request) =>
        new RegistrationValidator().Validate(request).Errors.Select(e => e.PropertyName).Distinct().ToArray();

    [Theory]
    [InlineData("सम्रिधि", true)]
    [InlineData("क्‍ष शर्मा", true)]
    [InlineData("Zoë D’Souza-Rao Jr.", true)]
    [InlineData("12345", false)]
    [InlineData("R2 D2", false)]
    [InlineData("Asha@", false)]
    [InlineData("--", false)]
    [InlineData("A", false)]
    [InlineData(null, false)]
    public void Name_has_letters_only(string? name, bool valid)
    {
        Assert.Equal(valid ? [] : ["FullName"], Problems(Signup(name: name!)));
        if (name is not null)
            Assert.Equal(valid, new UpdateProfileValidator().Validate(new UpdateProfileRequest { FullName = name })
                .IsValid);
    }

    [Theory]
    [InlineData("a.b+c@mail.example.in", true)]
    [InlineData("a..b@example.in", false)]
    [InlineData(".a@example.in", false)]
    [InlineData("a@example.1", false)]
    [InlineData("a@example", false)]
    public void Email_is_well_formed(string email, bool valid) =>
        Assert.Equal(valid ? [] : ["Email"], Problems(Signup(email: email)));

    [Theory]
    [InlineData("90000abcde")]
    [InlineData("5000000000")]
    [InlineData("900000000")]
    [InlineData("+919000000000")]
    [InlineData("९०००००००००")]
    public void Mobile_has_ten_digits_only(string mobile) =>
        Assert.Equal(["Mobile"], Problems(Signup(mobile: mobile)));

    [Theory]
    [InlineData("Sh0rt!")]
    [InlineData("nouppercase1!")]
    [InlineData("NOLOWERCASE1!")]
    [InlineData("NoNumber!")]
    [InlineData("NoSymbol12")]
    [InlineData("Password@123")]
    [InlineData("P@ssw0rd1")]
    [InlineData(null)]
    public void Weak_passwords_are_rejected(string? password)
    {
        Assert.Equal(["Password"], Problems(Signup(password: password!)));
        Assert.False(new ChangePasswordValidator()
            .Validate(new ChangePasswordRequest { CurrentPassword = "Sample#123", NewPassword = password! }).IsValid);
    }

    [Theory]
    [InlineData("Sector 5", "Kerala", "", "City")]
    [InlineData("Kochi", "Atlantis", "", "State")]
    [InlineData("Kochi", "Kerala", "<b>", "AddressLine2")]
    [InlineData("Kochi", "Kerala", "--", "AddressLine2")]
    public void Address_parts_are_checked(string city, string state, string line2, string field) =>
        Assert.Equal([field], Problems(Signup(city: city, state: state, line2: line2)));

    [Theory]
    [InlineData("North 24 Parganas", true)]
    [InlineData("24", false)]
    public void An_edit_keeps_an_older_state_name_and_numbered_districts(string district, bool valid)
    {
        var edit = new UpdateAddressRequest
        {
            AddressType = AddressType.Home, AddressLine1 = "C/o Asha, #12-A (1st floor)", City = "Barasat",
            State = "Bengal", PostalCode = "700124", District = district, CustomLabel = "<unused>"
        };
        Assert.Equal(valid, new UpdateAddressValidator().Validate(edit).IsValid);
    }

    [Theory]
    [InlineData("0.6", false)]
    [InlineData("1", true)]
    [InlineData("99.99", true)]
    [InlineData("99.999", false)]
    [InlineData("10000000.4", false)]
    public void Amounts_are_not_rounded_into_range(string amount, bool valid) =>
        Assert.Equal(valid, new RupeesAttribute(1, 10_000_000)
            .IsValid(decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture)));

    [Theory]
    [InlineData("Diwali 2026 🎉", true)]
    [InlineData("!!!", false)]
    [InlineData("Two\nlines", false)]
    public void List_name_is_readable(string name, bool valid)
    {
        var rule = typeof(ListInput).GetConstructors()[0].GetParameters()[0]
            .GetCustomAttributes(typeof(RegularExpressionAttribute), false).Cast<RegularExpressionAttribute>().Single();
        Assert.Equal(valid, rule.IsValid(name));
    }
}
