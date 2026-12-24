using DealWise.Domain.Shared;

namespace DealWise.Domain.Saved;

public sealed class SearchRecord(long userId, string query, DateTime searchedAt) : BaseEntity
{
    public const int Maximum = 50;

    public Guid PublicId { get; private set; } = Guid.NewGuid();
    public long UserId { get; private set; } = userId;
    public string Query { get; private set; } = query;
    public DateTime SearchedAt { get; private set; } = searchedAt;

    public void Repeat(DateTime instant) => SearchedAt = instant;
}
