namespace DealWise.Domain.Products;

// One variant as its store describes it, with its lowest current total.
public sealed record Comparable(Guid VariantId, long ProductId, string VariantKey, string Title, decimal Total)
{
    public const decimal PriceRange = 0.2m;

    private ProductKind? Kind { get; } = ProductKinds.Read(Title);

    // Everything except colour, such as memory, storage, size and pack.
    public string Specification { get; } = string.Join(" · ", VariantKey.Split(';', StringSplitOptions.RemoveEmptyEntries)
        .Where(part => !part.StartsWith(VariantAttributes.Colour + "=", StringComparison.Ordinal))
        .Select(part => part[(part.IndexOf('=', StringComparison.Ordinal) + 1)..]));

    private string Key { get; } = string.Join(';', VariantKey.Split(';')
        .Where(part => !part.StartsWith(VariantAttributes.Colour + "=", StringComparison.Ordinal)));

    // Same kind, same specification, same condition, another product and a similar price.
    public bool Matches(Comparable other) =>
        ProductId != other.ProductId && Kind is not null && Kind == other.Kind && Key.Length > 0 && Key == other.Key
        && ProductText.Parse(Title).IsUsed == ProductText.Parse(other.Title).IsUsed
        && Math.Abs(other.Total - Total) <= Total * PriceRange;
}
