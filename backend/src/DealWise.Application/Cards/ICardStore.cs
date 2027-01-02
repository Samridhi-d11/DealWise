namespace DealWise.Application.Cards;

public interface ICardStore
{
    Task<CardCatalog> ReadAsync(long owner, CancellationToken token);
    Task<CardResult> SaveAsync(long owner, Guid? id, CardInput input, CancellationToken token);
    Task<bool> RemoveAsync(long owner, Guid id, CancellationToken token);
}
