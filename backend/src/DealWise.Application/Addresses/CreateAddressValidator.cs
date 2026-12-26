using FluentValidation;

namespace DealWise.Application.Addresses;

public sealed class CreateAddressValidator : AbstractValidator<CreateAddressRequest>
{
    public CreateAddressValidator()
    {
        Include(new UpdateAddressValidator());
        this.ValidateListedState();
    }
}
