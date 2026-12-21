using FluentValidation;

namespace DealWise.Application.Accounts;

public sealed class RegistrationValidator : AbstractValidator<RegistrationRequest>
{
    public RegistrationValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Email).NotEmpty().MaximumLength(256).EmailAddress()
            .Matches(@"^[a-zA-Z0-9_.+\-]+@[a-zA-Z0-9\-]+(\.[a-zA-Z0-9\-]+)+\z");
        RuleFor(x => x.Mobile).MobileNumber();
        RuleFor(x => x.Password).StrongPassword();
        RuleFor(x => x.AddressLine1).NotEmpty().MaximumLength(200);
        RuleFor(x => x.AddressLine2).MaximumLength(200);
        RuleFor(x => x.AddressLine3).MaximumLength(200);
        RuleFor(x => x.AddressLine4).MaximumLength(200);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.State).NotEmpty().MaximumLength(100);
        RuleFor(x => x.PostalCode).NotEmpty().Matches(@"^[1-9][0-9]{5}\z")
            .WithMessage("Enter a valid six-digit PIN code.");
        RuleFor(x => x.AddressType).IsInEnum();
    }
}
