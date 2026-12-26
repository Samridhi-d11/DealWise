using DealWise.Application.Addresses;
using FluentValidation;

namespace DealWise.Application.Accounts;

public sealed class RegistrationValidator : AbstractValidator<RegistrationRequest>
{
    public RegistrationValidator()
    {
        RuleFor(x => x.FullName).PersonName();
        RuleFor(x => x.Email).NewEmail();
        RuleFor(x => x.Mobile).MobileNumber();
        RuleFor(x => x.Password).StrongPassword();
        this.ValidateLocation();
        this.ValidateListedState();
    }
}
