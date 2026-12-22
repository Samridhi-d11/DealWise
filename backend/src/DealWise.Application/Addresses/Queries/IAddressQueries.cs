namespace DealWise.Application.Addresses;

public interface IAddressQueries
{
    Task<AddressResponse[]> ListAsync(long owner, CancellationToken token);
}
