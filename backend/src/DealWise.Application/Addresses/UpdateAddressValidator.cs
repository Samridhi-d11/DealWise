using FluentValidation;

namespace DealWise.Application.Addresses;

public sealed class UpdateAddressValidator : AbstractValidator<UpdateAddressRequest>
{
    public UpdateAddressValidator()
    {
        this.ValidateLocation();
        RuleFor(x => x.District).MaximumLength(100);
        RuleFor(x => x.CustomLabel).MaximumLength(50)
            .Must(value => value is null || !value.Any(char.IsControl))
            .WithMessage("Enter a single-line label.");
    }
}
