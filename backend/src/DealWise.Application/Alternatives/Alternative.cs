namespace DealWise.Application.Alternatives;

public sealed record Alternative(Guid VariantId, string Product, string Variant, string Merchant, decimal Total,
    decimal Difference, string Specification, decimal? Rating, int? RatingCount, DateTime ObservedAt);

// A current listing of one variant. Rating belongs to that store's page.
public sealed record AlternativeListing(Guid VariantId, long ProductId, string Product, string Variant, string VariantKey,
    string Title, string Merchant, decimal Total, decimal? Rating, int? RatingCount, DateTime ObservedAt);

public interface IAlternativeReader
{
    Task<AlternativeListing[]> CurrentAsync(Guid variant, DateTime since, CancellationToken token);
    Task<AlternativeListing[]> OthersAsync(AlternativeListing chosen, DateTime since, CancellationToken token);
}
