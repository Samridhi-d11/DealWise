using System.Linq.Expressions;
using DealWise.Application.Validation;
using FluentValidation;

namespace DealWise.Application.Addresses;

public static class AddressRules
{
    private const string AddressCharacters = "Use letters, numbers and common address punctuation only.";

    public static void ValidateLocation<T>(this AbstractValidator<T> rules) where T : IAddressFields
    {
        rules.RuleFor(x => x.AddressLine1).NotEmpty().WithMessage("Enter your street address.")
            .MaximumLength(200)
            .Matches(TextPatterns.AddressText).WithMessage(AddressCharacters)
            .Matches(TextPatterns.HasLetterOrNumber).WithMessage("Enter a house, flat or building.");
        rules.OptionalText(x => x.AddressLine2, 200);
        rules.OptionalText(x => x.AddressLine3, 200);
        rules.OptionalText(x => x.AddressLine4, 200);
        rules.RuleFor(x => x.City).NotEmpty().WithMessage("Enter your city.")
            .MaximumLength(100)
            .Matches(TextPatterns.PlaceName).WithMessage("Use letters only, without numbers.")
            .Matches(TextPatterns.HasLetter).WithMessage("Enter a city name, with letters.");
        rules.RuleFor(x => x.State).NotEmpty().MaximumLength(100)
            .Matches(TextPatterns.PlaceName).WithMessage("Choose your state or UT.")
            .Matches(TextPatterns.HasLetter).WithMessage("Choose your state or UT.");
        rules.RuleFor(x => x.PostalCode).NotEmpty().Matches(@"^[1-9][0-9]{5}\z")
            .WithMessage("Enter a valid six-digit PIN code.");
        rules.RuleFor(x => x.AddressType).IsInEnum();
    }

    // Only for new addresses. One saved before the list existed may keep its own spelling when edited.
    public static void ValidateListedState<T>(this AbstractValidator<T> rules) where T : IAddressFields =>
        rules.RuleFor(x => x.State).Must(IndianStates.Contains).WithMessage("Choose your state or UT.");

    internal static void OptionalText<T>(
        this AbstractValidator<T> rules, Expression<Func<T, string?>> field, int limit) =>
        rules.RuleFor(field).MaximumLength(limit)
            .Matches(TextPatterns.AddressText).WithMessage(AddressCharacters)
            .Matches(TextPatterns.BlankOrHasLetterOrNumber)
            .WithMessage("Include letters or numbers, or leave it blank.");
}
