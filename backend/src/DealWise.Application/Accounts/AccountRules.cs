using FluentValidation;

namespace DealWise.Application.Accounts;

internal static class AccountRules
{
    internal static void MobileNumber<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().Matches(@"^[6-9][0-9]{9}\z")
            .WithMessage("Enter a 10-digit Indian mobile number.");

    internal static void StrongPassword<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().Length(8, 128)
            .Matches("[a-z]").Matches("[A-Z]").Matches("[0-9]").Matches(@"[^a-zA-Z0-9\s]");
}
