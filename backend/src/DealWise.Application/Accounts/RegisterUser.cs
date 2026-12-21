using FluentValidation;

namespace DealWise.Application.Accounts;

public sealed class RegisterUser(IValidator<RegistrationRequest> validator, IRegistrationStore? store = null)
{
    public async Task<RegistrationResult> ExecuteAsync(RegistrationRequest request, CancellationToken token)
    {
        await validator.ValidateAndThrowAsync(request, token);
        if (store is null) return RegistrationResult.Unavailable;

        return await store.TryCreateAsync(request, token)
            ? RegistrationResult.Created
            : RegistrationResult.DuplicateEmail;
    }
}
