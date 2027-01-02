using System.Text.RegularExpressions;
using DealWise.Domain.Products;

namespace DealWise.Application.Search;

// "Lipstick" or "Dove shampoo" names many products. Their prices are never compared with each other,
// so the shopper picks one of the products the stores returned.
internal static partial class BroadSearch
{
    private const int MaximumChoices = 8, MaximumWords = 6;

    internal static VariantChoice[] Choices(ProductText wanted, IEnumerable<string> titles, IReadOnlyList<Store> stores)
    {
        if (!wanted.IsBroad) return [];
        var names = titles.Where(title => wanted.Suggests(ProductText.Parse(title)))
            .Select(title => Shorten(title, stores))
            .Select(name => (Name: name, Text: ProductText.Parse(name)))
            .Where(x => x.Text.IsUsable && !x.Text.IsBroad && !x.Text.IsAccessory)
            .DistinctBy(x => x.Text.ProductKey).Take(MaximumChoices)
            .Select(x => new VariantChoice(x.Name, x.Name)).ToArray();
        return names.Length > 1 ? names : [];
    }

    // Keeps the product name at the start of a store title, without the selling words around it.
    private static string Shorten(string title, IReadOnlyList<Store> stores)
    {
        var name = title;
        foreach (var store in stores.Select(s => s.Name).Distinct())
            name = Regex.Replace(name, $@"\b{Regex.Escape(store)}(?:\.(?:in|com))?(?!\w)", " ",
                RegexOptions.IgnoreCase);
        name = SellingWords().Replace(name, " ").Trim(' ', '-', ':', '|', ',', '.');
        return string.Join(' ', Ending().Split(name)[0].Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Take(MaximumWords));
    }

    [GeneratedRegex(@"\b(?:buy|shop|online|at best price|best price|lowest price|price in india|in india)\b",
        RegexOptions.IgnoreCase)]
    private static partial Regex SellingWords();
    [GeneratedRegex(@"\s[-–—]\s|[,|(\[:;]|\.{2,}|…")] private static partial Regex Ending();
}
