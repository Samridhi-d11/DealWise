namespace DealWise.Domain.Products;

// Attributes that change what is being bought. A missing entry means the text did not say.
public sealed record VariantAttributes(IReadOnlyDictionary<string, string> Values)
{
    public const string Memory = "RAM", Storage = "STORAGE", Size = "SIZE", Quantity = "QUANTITY",
        Pack = "PACK", Colour = "COLOUR", Network = "NETWORK";

    // A title that states no pack size sells one.
    public const string Single = "1";

    private static readonly string[] Order = [Colour, Memory, Storage, Network, Size, Quantity, Pack];

    // What a title means when it does not say: one item, and the 5G model of a phone.
    private static readonly Dictionary<string, string> Usual = new() { [Pack] = Single, [Network] = "5G" };

    public static bool IsUsual(string name, string value) => Usual.GetValueOrDefault(name) == value;

    public string Key => string.Join(';', Values.OrderBy(v => v.Key, StringComparer.Ordinal)
        .Select(v => $"{v.Key}={v.Value}"));

    public string Label =>
        string.Join(" · ", Order.Where(Values.ContainsKey).Select(name => Describe(name, Values[name])));

    public VariantAttributes With(IEnumerable<KeyValuePair<string, string>> extra) =>
        new(Values.Concat(extra.Where(e => !Values.ContainsKey(e.Key))).ToDictionary());

    // A saved product was named without its usual values. Searching for it again must not ask about them.
    public VariantAttributes WithUsual() => With(Usual);

    public VariantAttributes WithoutUsual() => new(Values.Where(v => !IsUsual(v.Key, v.Value)).ToDictionary());

    private static string Describe(string name, string value) => name switch
    {
        Memory => value + " RAM",
        Size => "Size " + value,
        Pack => "Pack of " + value,
        Colour => string.Join(' ', value.Split(' ', '-').Select(word => char.ToUpperInvariant(word[0]) + word[1..])),
        _ => value
    };
}
