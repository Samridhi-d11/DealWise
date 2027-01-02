namespace DealWise.Application.Savings;

public interface IGiftCardQueries
{
    Task<GiftCardOption[]> ListAsync(CancellationToken token);
}
