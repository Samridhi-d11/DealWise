namespace DealWise.Domain.Products;

public static class OfferRanking
{
    public const int MaximumStores = 3;

    // Only complete totals are ranked. A winner needs a second store to beat.
    public static IReadOnlyList<T> Rank<T>(IEnumerable<T> offers, Func<T, long> store, Func<T, decimal?> total) =>
        offers.Where(o => total(o) is not null).GroupBy(store)
            .Select(group => group.MinBy(total)!).OrderBy(total).Take(MaximumStores).ToArray();

    public static bool HasWinner(int rankedStores) => rankedStores >= 2;
}
