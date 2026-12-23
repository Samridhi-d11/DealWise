using DealWise.Application.Addresses;
using FluentValidation;

namespace DealWise.Application.Accounts;

public sealed class RegistrationValidator : AbstractValidator<RegistrationRequest>
{
    public RegistrationValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(150).Matches(@"\p{L}");
        RuleFor(x => x.Email).NotEmpty().MaximumLength(256).EmailAddress()
            .Matches(@"^[a-zA-Z0-9_.+\-]+@[a-zA-Z0-9\-]+(\.[a-zA-Z0-9\-]+)+\z");
        RuleFor(x => x.Mobile).MobileNumber();
        RuleFor(x => x.Password).StrongPassword();
        this.ValidateLocation();
    }
}
