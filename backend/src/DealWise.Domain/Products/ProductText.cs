using System.Collections.Frozen;
using System.Text.RegularExpressions;

namespace DealWise.Domain.Products;

// Reads a typed query or merchant title into model words, edition markers and variant attributes.
public sealed partial class ProductText
{
    // Model words on each side of "for", as in "Rugged Armor for Galaxy S25". Both are empty without one.
    private sealed record Fitting(string[] Item, string[] Host)
    {
        public static readonly Fitting None = new([], []);

        public static Fitting Read(string[] words, FrozenSet<string> markers)
        {
            var split = Array.IndexOf(words, "for");
            return split < 0 ? None : new Fitting(ModelWords(words[..split]), ModelWords(words[split..]));

            string[] ModelWords(string[] part) =>
                part.Where(word => !markers.Contains(word) && ProductWords.IsName(word)).ToArray();
        }

        public Fitting Union(Fitting other) =>
            new(Item.Union(other.Item).ToArray(), Host.Union(other.Host).ToArray());
    }

    // A word such as ANC right after a model number names another model there: "Airdopes 141 ANC".
    // Anywhere else in a title it is only a feature.
    private sealed record Suffix(string ModelNumber, string Word);

    private readonly Fitting _fitting;
    private readonly string[] _named;
    private readonly Suffix[] _suffixes;

    private ProductText(string[] named, FrozenSet<string> markers, Fitting fitting, Suffix[] suffixes,
        VariantAttributes attributes)
    {
        (_named, _fitting, _suffixes, Markers, Attributes) = (named, fitting, suffixes, markers, attributes);
        Model = named.Where(word => !markers.Contains(word)).ToArray();
    }

    public IReadOnlyList<string> Model { get; }
    public FrozenSet<string> Markers { get; }
    public VariantAttributes Attributes { get; }
    public bool IsAccessory => Markers.Any(ProductWords.IsAccessory);
    public bool IsUsable => Model.Count > 0 && Model.Any(word => word.Length > 1);

    // Only a kind of product, or a single name with or without its kind. Many products fit such words.
    public bool IsBroad => Markers.Count == 0 && !Model.Any(HasDigit)
        && Model.Count(word => !ProductWords.Kinds.Contains(word)) <= 1;

    // A broad search fits a title with the same name and, when it gives any, one of the same kinds.
    public bool Suggests(ProductText title)
    {
        var words = title.Model.Select(Singular).ToHashSet(StringComparer.Ordinal);
        var kinds = Model.Where(ProductWords.Kinds.Contains).ToArray();
        return Model.Except(kinds).All(word => words.Contains(Singular(word)))
            && (kinds.Length == 0 || kinds.Any(word => words.Contains(Singular(word))));
    }

    private static string Singular(string word) => word.TrimEnd('s');

    // Word order in titles is not meaningful, so the key is sorted.
    public string ProductKey => string.Join(' ', Model.Concat(Markers).Distinct().Order(StringComparer.Ordinal));

    // Another wording of the same product, for two searches that found the same page. "Dash" and "Dash running shoes"
    // are one product. A number is never only wording, because "Buds" also finds the page of the "Buds 3".
    public bool IsRewordingOf(string productKey)
    {
        var (own, other) = (ProductKey.Split(' '), productKey.Split(' '));
        var differing = own.Except(other).Concat(other.Except(own)).ToArray();
        return differing.All(ProductWords.Kinds.Contains)
            || (own.Intersect(other).Any(HasDigit) && !differing.Any(HasDigit));
    }

    private static bool HasDigit(string word) => word.Any(char.IsDigit);

    public string Name => string.Join(' ', _named.Select(DisplayWord));

    // The title is this product, in this edition, and not a sibling model or something made for it.
    public bool IsNamedBy(ProductText title) =>
        Model.All(title.Model.Contains) && Markers.SetEquals(title.Markers)
        && !title.IsSiblingOf(this) && !title.IsMadeFor(this);

    // A search may name the suffix in another place, as in "Airdopes ANC 141".
    private bool IsSiblingOf(ProductText product) => product._suffixes.Except(_suffixes).Any()
        || _suffixes.Any(suffix =>
            product.Model.Contains(suffix.ModelNumber) && !product.Model.Contains(suffix.Word));

    private bool IsMadeFor(ProductText product) => _fitting.Item.Length > 0
        && product.Model.All(_fitting.Host.Contains) && !product.Model.All(_fitting.Item.Contains);

    // Fills gaps from a second description of the same page. Contradicting attributes become unknown.
    public ProductText CompletedBy(ProductText other)
    {
        var agreed = Attributes.Values.Where(v => other.Attributes.Values.GetValueOrDefault(v.Key, v.Value) == v.Value);
        var extra = other.Attributes.Values.Where(v => !Attributes.Values.ContainsKey(v.Key));
        return new ProductText(_named.Union(other._named).ToArray(), Markers.Union(other.Markers).ToFrozenSet(),
            _fitting.Union(other._fitting), _suffixes.Union(other._suffixes).ToArray(),
            new VariantAttributes(agreed.Concat(extra).ToDictionary()));
    }

    public ProductText WithAttributes(VariantAttributes attributes) =>
        new(_named, Markers, _fitting, _suffixes, attributes);

    // The order matters: each step sees only what the earlier ones left.
    public static ProductText Parse(string text)
    {
        var attributes = TitleAttributes.Read(TitlePhrases.Simplify(Normalize(text)));
        var remaining = attributes.Remaining;
        var words = Edges().Replace(remaining, " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var colours = string.Join(' ', ProductWords.ColoursIn(words));
        if (colours.Length > 0) attributes.Found[VariantAttributes.Colour] = colours;

        // XL is a size, except next to "Pro".
        HashSet<string> editions = words.Contains("pro") ? ["xl"] : [];
        words = words.Select(word => ProductWords.Marker(word, editions) ?? word).ToArray();
        var markers = words.Where(word => ProductWords.Marker(word, editions) is not null).ToFrozenSet();
        var named = words.Where(word => markers.Contains(word) || ProductWords.IsName(word)).Distinct().ToArray();
        return new ProductText(named, markers, Fitting.Read(words, markers), SuffixesIn(remaining),
            new VariantAttributes(attributes.Found));
    }

    private static Suffix[] SuffixesIn(string title) => ModelSuffix().Matches(title)
        .Select(match => new Suffix(match.Groups["number"].Value, match.Groups["suffix"].Value)).Distinct().ToArray();

    // Lower case words between single spaces, which is what the patterns of every later step expect.
    private static string Normalize(string text)
    {
        var lower = text.ToLowerInvariant().Replace("gray", "grey", StringComparison.Ordinal);
        lower = ShortMemory().Replace(lower, "$1 gb ");
        lower = ThousandsComma().Replace(lower, "$1");
        return " " + Separators().Replace(lower, " ") + " ";
    }

    private static readonly FrozenDictionary<string, string> Spellings = new Dictionary<string, string>
    {
        ["iphone"] = "iPhone", ["ipad"] = "iPad", ["macbook"] = "MacBook", ["airpods"] = "AirPods",
        ["oneplus"] = "OnePlus"
    }.ToFrozenDictionary(StringComparer.Ordinal);

    private static string DisplayWord(string word) => Spellings.GetValueOrDefault(word)
        ?? (HasDigit(word) ? word.ToUpperInvariant() : char.ToUpperInvariant(word[0]) + word[1..]);

    [GeneratedRegex(@"[^\p{L}\p{M}\p{N}.+]+")]
    private static partial Regex Separators();
    [GeneratedRegex(@"(?<![\w.])(\d{1,2})[+/](?=\d{2,4}\s?(?:gb|tb)\b)")]
    private static partial Regex ShortMemory();
    [GeneratedRegex(@"(?<![\w.,])(\d{1,2}),(?=\d{3}\s?(?:ml|g|gms?|grams?)\b)")]
    private static partial Regex ThousandsComma();
    // A product code has letters and digits. "5000mah" and "30w" are measurements.
    // Spaces are also left where a size or network was taken out, as in "M15 5G Prime".
    [GeneratedRegex(@"(?<=\s)(?<number>[a-z]+\d+[a-z]*|\d{1,3})\s+"
        + @"(?<suffix>power|prime|stylus|classic|fusion|elite|anc|gen(?=\s[2-9]\s))(?=\s)"
        + @"(?!\s(?:bank|adapter|cable|supply|delivery|saving|button))")]
    private static partial Regex ModelSuffix();
    [GeneratedRegex(@"(?<=\s)[.+]+|[.+]+(?=\s)")]
    private static partial Regex Edges();
}
