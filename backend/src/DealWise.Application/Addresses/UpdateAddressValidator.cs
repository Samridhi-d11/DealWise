using DealWise.Application.Validation;
using DealWise.Domain.Accounts;
using FluentValidation;

namespace DealWise.Application.Addresses;

public sealed class UpdateAddressValidator : AbstractValidator<UpdateAddressRequest>
{
    public UpdateAddressValidator()
    {
        this.ValidateLocation();
        // Numbers stay allowed here because of names such as "North 24 Parganas".
        this.OptionalText(x => x.District, 100);
        RuleFor(x => x.District).Matches(TextPatterns.BlankOrHasLetter)
            .WithMessage("Enter a district name, with letters.");
        // A label is saved only for "Other", so text left from another choice does not block saving.
        When(x => x.AddressType == AddressType.Other, () => this.OptionalText(x => x.CustomLabel, 50));
    }
}
