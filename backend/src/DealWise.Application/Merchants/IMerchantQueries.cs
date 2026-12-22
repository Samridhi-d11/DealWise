namespace DealWise.Application.Merchants;

public interface IMerchantQueries
{
    Task<MerchantOption[]> ListAsync(CancellationToken token);
}
