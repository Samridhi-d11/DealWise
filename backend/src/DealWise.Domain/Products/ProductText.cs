using System.Collections.Frozen;
using System.Globalization;
using System.Text.RegularExpressions;

namespace DealWise.Domain.Products;

// Reads a typed query or merchant title into model words, edition markers and variant attributes.
public sealed partial class ProductText
{
    private static readonly FrozenSet<string> Editions = Words(
        "ultra plus pro max mini fe edge lite air refurbished renewed used preowned unboxed");
    private static readonly FrozenSet<string> Used = Words("refurbished renewed used preowned unboxed");
    private static readonly FrozenSet<string> Accessories = Words(
        "case cover protector charger cable strap skin adapter holder stand tempered compatible replacement bundle combo");
    private static readonly FrozenSet<string> Colours = Words(
        "black white blue navy icyblue mint silver grey green red pink gold purple yellow orange beige brown violet lavender cream teal maroon olive coral graphite");
    // Kinds of product, not names. More can be added as shoppers need them.
    private static readonly FrozenSet<string> Kinds = Words(
        "lipstick lipsticks lipbalm lip lips balm gloss liner kajal eyeliner mascara foundation concealer compact makeup " +
        "matte liquid serum moisturiser moisturizer cream lotion shampoo conditioner sunscreen cleanser face wash hair body oil soap " +
        "perfume deodorant shoe shoes sneaker sneakers running casual sports sandals slippers shirt shirts tshirt jeans dress kurta " +
        "saree jacket bag bags backpack watch watches smartwatch headphone headphones earphone earphones earbuds headset wireless " +
        "bluetooth speaker speakers laptop laptops notebook tablet tablets tv television monitor camera printer fridge refrigerator " +
        "washing machine microwave cooker kettle fan heater trimmer dryer iron bottle toy toys book books");
    private static readonly FrozenSet<string> Noise = Words(
        "a an and the with for of in by on at to from buy online india best price new latest smartphone mobile phone " +
        "storage ram rom memory internal colour color size uk pack set men women mens womens unisex lte dual sim");

    private ProductText(string[] words, FrozenSet<string> markers, VariantAttributes attributes) =>
        (Model, Markers, Attributes) = (words, markers, attributes);

    public IReadOnlyList<string> Model { get; }
    public FrozenSet<string> Markers { get; }
    public VariantAttributes Attributes { get; }
    public bool IsAccessory => Markers.Overlaps(Accessories);
    public bool IsUsed => Markers.Overlaps(Used);
    public bool IsUsable => Model.Count > 0 && Model.Any(word => word.Length > 1);

    // Only a kind of product, or a single name with or without its kind. Many products fit such words.
    public bool IsBroad => Markers.Count == 0 && !Model.Any(word => word.Any(char.IsDigit))
        && Model.Count(word => !Kinds.Contains(word)) <= 1;

    // A broad search fits a title with the same name and, when it gives any, one of the same kinds.
    public bool Suggests(ProductText title)
    {
        var words = title.Model.Select(Singular).ToHashSet(StringComparer.Ordinal);
        var kinds = Model.Where(Kinds.Contains).ToArray();
        return Model.Except(kinds).All(word => words.Contains(Singular(word)))
            && (kinds.Length == 0 || kinds.Any(word => words.Contains(Singular(word))));
    }

    private static string Singular(string word) => word.TrimEnd('s');

    // Word order in titles is not meaningful, so the key is sorted.
    public string ProductKey => string.Join(' ', Model.Concat(Markers).Distinct().Order(StringComparer.Ordinal));

    public string Name => string.Join(' ', Model.Concat(Markers.Order(StringComparer.Ordinal)).Distinct().Select(Title));

    // Fills gaps from a second description of the same page. Contradicting attributes become unknown.
    public ProductText CompletedBy(ProductText other)
    {
        var agreed = Attributes.Values.Where(v => other.Attributes.Values.GetValueOrDefault(v.Key, v.Value) == v.Value);
        var extra = other.Attributes.Values.Where(v => !Attributes.Values.ContainsKey(v.Key));
        return new ProductText(Model.Union(other.Model).ToArray(), Markers.Union(other.Markers).ToFrozenSet(),
            new VariantAttributes(agreed.Concat(extra).ToDictionary()));
    }

    public ProductText WithAttributes(VariantAttributes attributes) => new(Model.ToArray(), Markers, attributes);

    public static ProductText Parse(string text)
    {
        var remaining = " " + Separators().Replace(text.ToLowerInvariant().Replace("gray", "grey", StringComparison.Ordinal), " ") + " ";
        // "5G" is a mobile network. "5 g" with a space is a weight.
        remaining = MobileNetwork().Replace(remaining, " ");
        remaining = PlusSuffix().Replace(remaining, "$1 plus ");
        var found = new Dictionary<string, string>();
        remaining = Take(remaining, PackSize(), found, VariantAttributes.Pack, m => Number(Group(m)));
        remaining = Take(remaining, ShoeSize(), found, VariantAttributes.Size, m => Number(Group(m)));
        remaining = Take(remaining, MemorySize(), found, VariantAttributes.Memory, m => Group(m) + " GB");
        remaining = Take(remaining, Capacity(), found, null, m => $"{Group(m)} {m.Groups[2].Value.ToUpperInvariant()}");
        remaining = Take(remaining, Volume(), found, VariantAttributes.Quantity, m => $"{Number(Group(m))} {m.Groups[2].Value}");

        var words = Edges().Replace(remaining, " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var colours = words.Where(Colours.Contains).Distinct().Order(StringComparer.Ordinal).ToArray();
        if (colours.Length > 0) found[VariantAttributes.Colour] = string.Join(' ', colours);
        var markers = words.Where(w => Editions.Contains(w) || Accessories.Contains(w)).ToFrozenSet();
        var model = words.Where(w => !markers.Contains(w) && !Colours.Contains(w) && !Noise.Contains(w))
            .Distinct().ToArray();
        return new ProductText(model, markers, new VariantAttributes(found));
    }

    private static string Take(string text, Regex pattern, Dictionary<string, string> found, string? name,
        Func<Match, string> read) => pattern.Replace(text, match =>
        {
            var value = read(match);
            // Phones list RAM without a label. No current model ships with less than 32 GB of storage.
            var key = name ?? (value.EndsWith("GB", StringComparison.Ordinal) &&
                int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) < 32
                    ? VariantAttributes.Memory : VariantAttributes.Storage);
            found.TryAdd(key, value);
            return " ";
        });

    private static string Group(Match match) => match.Groups.Cast<Group>().Skip(1).First(g => g.Success).Value;

    private static string Number(string value) =>
        decimal.Parse(value, CultureInfo.InvariantCulture).ToString("0.##", CultureInfo.InvariantCulture);

    private static readonly FrozenDictionary<string, string> Spellings = new Dictionary<string, string>
    {
        ["iphone"] = "iPhone", ["ipad"] = "iPad", ["macbook"] = "MacBook", ["airpods"] = "AirPods", ["oneplus"] = "OnePlus"
    }.ToFrozenDictionary(StringComparer.Ordinal);

    private static string Title(string word) => Spellings.GetValueOrDefault(word)
        ?? (word.Any(char.IsDigit) ? word.ToUpperInvariant() : char.ToUpperInvariant(word[0]) + word[1..]);

    private static FrozenSet<string> Words(string list) => list.Split(' ').ToFrozenSet(StringComparer.Ordinal);

    [GeneratedRegex(@"[^\p{L}\p{M}\p{N}.+]+")] private static partial Regex Separators();
    [GeneratedRegex(@"(?<=\s)[2-5]g(?=\s)")] private static partial Regex MobileNetwork();
    [GeneratedRegex(@"(?<=\s)([a-z]*\d+[a-z]*)\s?\+(?=\s)")] private static partial Regex PlusSuffix();
    [GeneratedRegex(@"(?<=\s)(?:(?:pack|set)\sof\s(\d{1,3})|(\d{1,3})\s?(?:pack|pcs|pieces))(?=\s)")] private static partial Regex PackSize();
    [GeneratedRegex(@"(?<=\s)(?:uk|size)\s?(?:uk\s?)?(\d{1,2}(?:\.5)?)(?=\s)")] private static partial Regex ShoeSize();
    [GeneratedRegex(@"(?<=\s)(\d{1,2})\s?gb\sram(?=\s)")] private static partial Regex MemorySize();
    [GeneratedRegex(@"(?<=\s)(\d{1,4})\s?(gb|tb)(?=\s)")] private static partial Regex Capacity();
    [GeneratedRegex(@"(?<=\s)(\d{1,4}(?:\.\d{1,2})?)\s?(ml|l|g|kg)(?=\s)")] private static partial Regex Volume();
    [GeneratedRegex(@"(?<=\s)[.+]+|[.+]+(?=\s)")] private static partial Regex Edges();
}
