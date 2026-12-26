namespace DealWise.Domain.Shared;

// Shoppers read dates in India, which keeps one offset all year.
public static class IndiaTime
{
    public static readonly TimeSpan Offset = new(5, 30, 0);

    public static DateOnly DateOf(DateTime utc) => DateOnly.FromDateTime(utc + Offset);
}
