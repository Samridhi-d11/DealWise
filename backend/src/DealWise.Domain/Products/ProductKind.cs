using System.Text.RegularExpressions;

namespace DealWise.Domain.Products;

public enum ProductKind
{
    Phone = 1,
    Tablet,
    Laptop,
    Television,
    Headphones,
    Watch,
    Shoes,
    Serum,
    Moisturiser,
    Shampoo,
    Sunscreen
}

// Read only from words a store uses in its title. An unclear title has no kind and gets no category offers.
public static partial class ProductKinds
{
    public static ProductKind? Read(string title)
    {
        if (ProductText.Parse(title).IsAccessory) return null;
        var kinds = Patterns.Where(p => p.Pattern.IsMatch(title)).Select(p => p.Kind).ToArray();
        // A 5G tablet or a phone sold with a watch is not simply a phone.
        if (kinds is [ProductKind.Phone, var other])
            return other is ProductKind.Tablet or ProductKind.Laptop ? other : null;
        return kinds.Length == 1 ? kinds[0] : null;
    }

    private static readonly (ProductKind Kind, Regex Pattern)[] Patterns =
    [
        (ProductKind.Phone, Phone()), (ProductKind.Tablet, Tablet()), (ProductKind.Laptop, Laptop()),
        (ProductKind.Television, Television()), (ProductKind.Headphones, Headphones()), (ProductKind.Watch, Watch()),
        (ProductKind.Shoes, Shoes()), (ProductKind.Serum, Serum()), (ProductKind.Moisturiser, Moisturiser()),
        (ProductKind.Shampoo, Shampoo()), (ProductKind.Sunscreen, Sunscreen())
    ];

    private const RegexOptions Any = RegexOptions.IgnoreCase;
    [GeneratedRegex(@"\b(?:smart ?phone|mobile phone|iphone|5g|4g)\b", Any)] private static partial Regex Phone();
    [GeneratedRegex(@"\b(?:tablet|tab|ipad)\b", Any)] private static partial Regex Tablet();
    [GeneratedRegex(@"\b(?:laptop|notebook|macbook|chromebook)\b", Any)] private static partial Regex Laptop();
    [GeneratedRegex(@"\b(?:smart tv|television|led tv|oled tv|qled tv)\b", Any)]
    private static partial Regex Television();
    [GeneratedRegex(@"\b(?:headphones?|earphones?|earbuds?|headset)\b", Any)] private static partial Regex Headphones();
    [GeneratedRegex(@"\b(?:smart ?watch|watch)\b", Any)] private static partial Regex Watch();
    [GeneratedRegex(@"\b(?:shoes?|sneakers?)\b", Any)] private static partial Regex Shoes();
    [GeneratedRegex(@"\bserum\b", Any)] private static partial Regex Serum();
    [GeneratedRegex(@"\bmoistur(?:is|iz)er\b", Any)] private static partial Regex Moisturiser();
    [GeneratedRegex(@"\bshampoo\b", Any)] private static partial Regex Shampoo();
    [GeneratedRegex(@"\bsun ?screen\b", Any)] private static partial Regex Sunscreen();
}
