namespace DealWise.Domain.Savings;

public sealed record OrderLine(long ProductId, decimal Amount);

// One checkout at one store.
public sealed record Order(long MerchantId, IReadOnlyList<OrderLine> Lines, decimal Delivery)
{
    public decimal Goods => Lines.Sum(line => line.Amount);
}
