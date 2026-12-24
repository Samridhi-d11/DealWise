using FluentValidation;

namespace DealWise.Application.Addresses;

public static class AddressRules
{
    public static void ValidateLocation<T>(this AbstractValidator<T> rules) where T : IAddressFields
    {
        rules.RuleFor(x => x.AddressLine1).NotEmpty().MaximumLength(200).Matches(@"[\p{L}\p{N}]");
        rules.RuleFor(x => x.AddressLine2).MaximumLength(200);
        rules.RuleFor(x => x.AddressLine3).MaximumLength(200);
        rules.RuleFor(x => x.AddressLine4).MaximumLength(200);
        rules.RuleFor(x => x.City).NotEmpty().MaximumLength(100).Matches(@"\p{L}");
        rules.RuleFor(x => x.State).NotEmpty().MaximumLength(100);
        rules.RuleFor(x => x.PostalCode).NotEmpty().Matches(@"^[1-9][0-9]{5}\z")
            .WithMessage("Enter a valid six-digit PIN code.");
        rules.RuleFor(x => x.AddressType).IsInEnum();
    }
}
