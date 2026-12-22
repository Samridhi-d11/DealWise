namespace DealWise.Application.Benefits;

public interface IWalletReader
{
    Task<Wallet> ReadAsync(long owner, CancellationToken token);
    Task<long?> FindMerchantAsync(string code, CancellationToken token);
}
