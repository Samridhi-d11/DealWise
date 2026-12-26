using System.Collections.Frozen;
using System.Globalization;
using System.Text.RegularExpressions;

namespace DealWise.Domain.Products;

// Reads a typed query or merchant title into model words, edition markers and variant attributes.
public sealed partial class ProductText
{
    private static readonly FrozenSet<string> Editions = Words(
        "ultra plus pro max mini fe edge lite air fold flip ce neo turbo se note refurbished renewed used preowned unboxed");
    private static readonly FrozenSet<string> Used = Words("refurbished renewed used preowned unboxed");
    private static readonly FrozenSet<string> Accessories = Words(
        "case cover protector charger cable strap skin adapter holder stand tempered compatible replacement bundle combo " +
        "pouch guard bumper bands");
    private static readonly FrozenSet<string> Colours = Words(
        "black white blue navy icyblue mint silver grey green red pink gold purple yellow orange beige brown violet lavender cream teal maroon olive coral graphite rose-gold");
    // Colours with their own name. Next to a plain colour, as in "Midnight Black", the plain one counts.
    private static readonly FrozenSet<string> Shades = Words(
        "ultramarine midnight starlight obsidian porcelain cyan turquoise magenta indigo burgundy khaki champagne bronze " +
        "ivory natural-titanium desert-titanium");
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

    // Model words on each side of "for", as in "Rugged Armor for Galaxy S25". Both are empty without one.
    private sealed record Fitting(string[] Item, string[] Host)
    {
        public static readonly Fitting None = new([], []);

        public Fitting Union(Fitting other) =>
            new(Item.Union(other.Item).ToArray(), Host.Union(other.Host).ToArray());
    }

    private readonly Fitting _fitting;
    private readonly string[] _named;

    private ProductText(string[] named, FrozenSet<string> markers, Fitting fitting, VariantAttributes attributes)
    {
        (_named, _fitting, Markers, Attributes) = (named, fitting, markers, attributes);
        Model = named.Where(word => !markers.Contains(word)).ToArray();
    }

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

    public string Name => string.Join(' ', _named.Select(Title));

    // The title is this product, in this edition, and not something made for it.
    public bool IsNamedBy(ProductText title) =>
        Model.All(title.Model.Contains) && Markers.SetEquals(title.Markers) && !title.IsMadeFor(this);

    private bool IsMadeFor(ProductText product) => _fitting.Item.Length > 0
        && product.Model.All(_fitting.Host.Contains) && !product.Model.All(_fitting.Item.Contains);

    // Fills gaps from a second description of the same page. Contradicting attributes become unknown.
    public ProductText CompletedBy(ProductText other)
    {
        var agreed = Attributes.Values.Where(v => other.Attributes.Values.GetValueOrDefault(v.Key, v.Value) == v.Value);
        var extra = other.Attributes.Values.Where(v => !Attributes.Values.ContainsKey(v.Key));
        return new ProductText(_named.Union(other._named).ToArray(), Markers.Union(other.Markers).ToFrozenSet(),
            _fitting.Union(other._fitting), new VariantAttributes(agreed.Concat(extra).ToDictionary()));
    }

    public ProductText WithAttributes(VariantAttributes attributes) => new(_named, Markers, _fitting, attributes);

    public static ProductText Parse(string text)
    {
        var lower = text.ToLowerInvariant().Replace("gray", "grey", StringComparison.Ordinal);
        var found = new Dictionary<string, string>();
        var remaining = " " + Separators().Replace(
            ThousandsComma().Replace(ShortMemory().Replace(lower, "$1 gb "), "$1"), " ") + " ";
        remaining = TitlePhrases.Simplify(remaining);
        // "5G" is a mobile network. "5 g" with a space is a weight. A 5G phone also lists the older networks.
        var networks = MobileNetwork().Matches(remaining).Select(m => m.Groups[1].Value).ToArray();
        if (networks.Contains("5")) found[VariantAttributes.Network] = "5G";
        else if (networks.Contains("4")) found[VariantAttributes.Network] = "4G";
        remaining = MobileNetwork().Replace(remaining, " ");
        // "8GB + 128GB" lists two sizes. Any other plus belongs to the model, as in "S25+".
        remaining = JoinedCapacity().Replace(remaining, "$1 ");
        remaining = PlusSuffix().Replace(remaining, "$1 plus ");
        remaining = Take(remaining, PackSize(), found, VariantAttributes.Pack, m => Number(Group(m)));
        remaining = Take(remaining, ShoeSize(), found, VariantAttributes.Size, m => Number(Group(m)));
        if (!found.ContainsKey(VariantAttributes.Size))
            remaining = Take(remaining, SizeBeforeUk(), found, VariantAttributes.Size, m => Number(Group(m)));
        remaining = Take(remaining, MemorySize(), found, VariantAttributes.Memory, m => Group(m) + " GB");
        remaining = TakeLargeMemory(remaining, found);
        remaining = Take(remaining, Capacity(), found, null, m => CapacityOf(Group(m), m.Groups[2].Value));
        remaining = Take(remaining, Volume(), found, VariantAttributes.Quantity, m => Amount(Group(m), m.Groups[2].Value));

        var words = Edges().Replace(remaining, " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var plain = words.Any(Colours.Contains) ? Colours : Shades;
        var colours = words.Where(plain.Contains).Distinct().Order(StringComparer.Ordinal).ToArray();
        if (colours.Length > 0) found[VariantAttributes.Colour] = string.Join(' ', colours);
        // Some words are an edition only in one place: "Power" after a model number, and XL next to "Pro".
        var editions = Siblings().Matches(remaining).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
        if (words.Contains("pro")) editions.Add("xl");
        words = words.Select(w => Marker(w, editions) ?? w).ToArray();
        var markers = words.Where(w => Marker(w, editions) is not null).ToFrozenSet();
        var split = Array.IndexOf(words, "for");
        var fitting = split < 0 ? Fitting.None : new Fitting(ModelWords(words[..split]), ModelWords(words[split..]));
        return new ProductText(words.Where(w => markers.Contains(w) || IsName(w)).Distinct().ToArray(), markers, fitting,
            new VariantAttributes(found));

        string[] ModelWords(string[] part) => part.Where(w => !markers.Contains(w) && IsName(w)).ToArray();
    }

    private static bool IsName(string word) => !Colours.Contains(word) && !Shades.Contains(word) && !Noise.Contains(word);

    // Accessories count in the plural too, so "covers" is read as "cover".
    private static string? Marker(string word, HashSet<string> editions)
    {
        if (Editions.Contains(word) || editions.Contains(word)) return word;
        string[] forms = [word, word.EndsWith('s') ? word[..^1] : word, word.EndsWith("es", StringComparison.Ordinal) ? word[..^2] : word];
        return forms.FirstOrDefault(Accessories.Contains);
    }

    // Laptops list RAM and storage side by side, as in "32GB 1TB". Storage is then at least four times the RAM.
    private static string TakeLargeMemory(string text, Dictionary<string, string> found) =>
        LargeMemory().Replace(text, match =>
        {
            var (memory, storage, unit) = (match.Groups[1].Value, match.Groups[2].Value, match.Groups[3].Value);
            var size = int.Parse(storage, CultureInfo.InvariantCulture) * (unit == "tb" ? 1024 : 1);
            if (size < 4 * int.Parse(memory, CultureInfo.InvariantCulture)) return match.Value;
            found.TryAdd(VariantAttributes.Memory, memory + " GB");
            found.TryAdd(VariantAttributes.Storage, CapacityOf(storage, unit));
            return " ";
        });

    private static string CapacityOf(string value, string unit)
    {
        var size = int.Parse(value, CultureInfo.InvariantCulture);
        return unit == "gb" && size >= 1024 && size % 1024 == 0 ? $"{size / 1024} TB" : $"{value} {unit.ToUpperInvariant()}";
    }

    // One spelling for each amount, so "1000 ml", "1 l" and "1 litre" are the same size.
    private static string Amount(string value, string unit)
    {
        var isLarge = unit[0] is 'l' or 'k';
        var isWeight = unit[0] is 'g' or 'k';
        var small = decimal.Parse(value, CultureInfo.InvariantCulture) * (isLarge ? 1000 : 1);
        return small >= 1000 ? $"{Number(small / 1000)} {(isWeight ? "kg" : "l")}" : $"{Number(small)} {(isWeight ? "g" : "ml")}";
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

    private static string Number(string value) => Number(decimal.Parse(value, CultureInfo.InvariantCulture));

    private static string Number(decimal value) => value.ToString("0.#####", CultureInfo.InvariantCulture);

    private static readonly FrozenDictionary<string, string> Spellings = new Dictionary<string, string>
    {
        ["iphone"] = "iPhone", ["ipad"] = "iPad", ["macbook"] = "MacBook", ["airpods"] = "AirPods", ["oneplus"] = "OnePlus"
    }.ToFrozenDictionary(StringComparer.Ordinal);

    private static string Title(string word) => Spellings.GetValueOrDefault(word)
        ?? (word.Any(char.IsDigit) ? word.ToUpperInvariant() : char.ToUpperInvariant(word[0]) + word[1..]);

    private static FrozenSet<string> Words(string list) => list.Split(' ').ToFrozenSet(StringComparer.Ordinal);

    [GeneratedRegex(@"[^\p{L}\p{M}\p{N}.+]+")] private static partial Regex Separators();
    [GeneratedRegex(@"(?<=\s)([2-5])g(?=\s)")] private static partial Regex MobileNetwork();
    [GeneratedRegex(@"(?<![\w.])(\d{1,2})[+/](?=\d{2,4}\s?(?:gb|tb)\b)")] private static partial Regex ShortMemory();
    [GeneratedRegex(@"(?<=\s)(\d{1,4}\s?(?:gb|tb))\s?\+\s?(?=\d{1,4}\s?(?:gb|tb)\s)")] private static partial Regex JoinedCapacity();
    [GeneratedRegex(@"(?<=\s)([a-z]*\d+[a-z]*)\s?\+(?=\s)")] private static partial Regex PlusSuffix();
    [GeneratedRegex(@"(?<=\s)(?:(?:pack|set)\sof\s(\d{1,3})|(\d{1,3})\s?(?:pack|pcs|pieces))(?=\s)")] private static partial Regex PackSize();
    [GeneratedRegex(@"(?<=\s)(?:uk|size)\s?(?:uk\s?)?(\d{1,2}(?:\.5)?)(?=\s)")] private static partial Regex ShoeSize();
    [GeneratedRegex(@"(?<=\s)(\d{1,2}(?:\.5)?)\s?uk(?=\s)")] private static partial Regex SizeBeforeUk();
    [GeneratedRegex(@"(?<![\w.,])(\d{1,2}),(?=\d{3}\s?(?:ml|g|gms?|grams?)\b)")] private static partial Regex ThousandsComma();
    // A product code has letters and digits. "5000mah" and "30w" are measurements.
    [GeneratedRegex(@"(?<=\s(?:[a-z]+\d+[a-z]*|\d{1,3})\s)(power|prime|stylus|classic)(?=\s)(?!\s(?:bank|adapter|cable|supply|delivery|saving|button))")] private static partial Regex Siblings();
    [GeneratedRegex(@"(?<=\s)(\d{1,2})\s?gb\s(?:ram|(?:lp)?ddr\w*(?:\sram)?)(?=\s)")] private static partial Regex MemorySize();
    [GeneratedRegex(@"(?<=\s)(32|36|48|64|96)\s?gb\s(\d{1,4})\s?(gb|tb)(?=\s)")] private static partial Regex LargeMemory();
    [GeneratedRegex(@"(?<=\s)(\d{1,4})\s?(gb|tb)(?=\s)")] private static partial Regex Capacity();
    [GeneratedRegex(@"(?<=\s)(\d{1,5}(?:\.\d{1,3})?)\s?(ml|l|ltrs?|lit(?:re|er)s?|g|gms?|grams?|kgs?)(?=\s)")] private static partial Regex Volume();
    [GeneratedRegex(@"(?<=\s)[.+]+|[.+]+(?=\s)")] private static partial Regex Edges();
}
