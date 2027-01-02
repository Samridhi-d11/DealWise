namespace DealWise.Application.Accounts;

public interface IRegistrationStore
{
    Task<bool> TryCreateAsync(RegistrationRequest request, CancellationToken cancellationToken);
}
