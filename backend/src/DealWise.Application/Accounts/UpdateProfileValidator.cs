using FluentValidation;

namespace DealWise.Application.Accounts;

public sealed class UpdateProfileValidator : AbstractValidator<UpdateProfileRequest>
{
    public UpdateProfileValidator()
    {
        RuleFor(x => x).Must(x => x.FullName is not null || x.Mobile is not null)
            .WithMessage("Provide a name or mobile number.");
        When(x => x.FullName is not null, () => RuleFor(x => x.FullName).NotEmpty().MaximumLength(150).Matches(@"\p{L}"));
        When(x => x.Mobile is not null, () => RuleFor(x => x.Mobile!).MobileNumber());
    }
}
