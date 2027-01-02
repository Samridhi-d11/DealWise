using DealWise.Application.Validation;
using FluentValidation;

namespace DealWise.Application.Accounts;

internal static class AccountRules
{
    // Compared after digits and symbols are removed, so "Password@123" and "P@ssw0rd1" are caught.
    private static readonly HashSet<string> CommonWords =
    [
        "password", "passwrd", "pssword", "psswrd", "qwerty", "welcome", "admin", "abc", "abcd",
        "test", "user", "login", "letmein", "iloveyou", "india", "dealwise"
    ];

    internal static void PersonName<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Enter your full name.")
            .MaximumLength(150).WithMessage("Use up to 150 characters.")
            .Matches(TextPatterns.PersonName).WithMessage("Use letters only, without numbers or symbols.")
            .Matches(TextPatterns.HasLetter).WithMessage("Use your name, with letters.")
            .Matches(TextPatterns.TwoCharacters).WithMessage("Use at least 2 characters.");

    internal static void NewEmail<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Enter your email address.")
            .MaximumLength(256).WithMessage("Use up to 256 characters.")
            .Matches(@"^[a-zA-Z0-9_+\-]+(\.[a-zA-Z0-9_+\-]+)*@([a-zA-Z0-9\-]+\.)+[a-zA-Z]{2,}\z")
            .WithMessage("Enter a valid email address.");

    internal static void MobileNumber<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().Matches(@"^[6-9][0-9]{9}\z")
            .WithMessage("Enter a 10-digit Indian mobile number.");

    internal static void StrongPassword<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Enter a password.")
            .Length(8, 128).WithMessage("Use 8 to 128 characters.")
            .Matches("[a-z]").WithMessage("Include a lowercase letter.")
            .Matches("[A-Z]").WithMessage("Include an uppercase letter.")
            .Matches("[0-9]").WithMessage("Include a number.")
            .Matches(@"[^a-zA-Z0-9\s]").WithMessage("Include a symbol.")
            .Must(password => !CommonWords.Contains(LettersOf(password)))
            .WithMessage("This password is easy to guess. Choose a different one.");

    private static string LettersOf(string password) =>
        string.Concat(password.Where(char.IsAsciiLetter)).ToLowerInvariant();
}
