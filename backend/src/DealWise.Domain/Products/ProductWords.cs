using System.Collections.Frozen;

namespace DealWise.Domain.Products;

// The vocabulary that decides what each word of a title means.
internal static class ProductWords
{
    private static readonly FrozenSet<string> Editions = Words(
        "ultra plus pro max mini fe edge lite air fold flip ce neo turbo se note refurbished renewed used preowned " +
        "unboxed");
    private static readonly FrozenSet<string> Accessories = Words(
        "case cover protector charger cable strap skin adapter holder stand tempered compatible replacement bundle " +
        "combo pouch guard bumper bands");
    private static readonly FrozenSet<string> Colours = Words(
        "black white blue navy icyblue mint silver grey green red pink gold purple yellow orange beige brown " +
        "violet lavender cream teal maroon olive coral graphite rose-gold");
    // Colours with their own name. Next to a plain colour, as in "Midnight Black", the plain one counts.
    private static readonly FrozenSet<string> Shades = Words(
        "ultramarine midnight starlight obsidian porcelain cyan turquoise magenta indigo burgundy khaki champagne " +
        "bronze ivory natural-titanium desert-titanium");
    private static readonly FrozenSet<string> Noise = Words(
        "a an and the with for of in by on at to from buy online india best price new latest smartphone mobile " +
        "phone storage ram rom memory internal colour color size uk pack set men women mens womens unisex lte dual " +
        "sim");

    internal static FrozenSet<string> Used { get; } = Words("refurbished renewed used preowned unboxed");

    // Kinds of product, not names. More can be added as shoppers need them.
    internal static FrozenSet<string> Kinds { get; } = Words(
        "lipstick lipsticks lipbalm lip lips balm gloss liner kajal eyeliner mascara foundation concealer compact " +
        "makeup matte liquid serum moisturiser moisturizer cream lotion shampoo conditioner sunscreen cleanser " +
        "face wash hair body oil soap perfume deodorant shoe shoes sneaker sneakers running casual sports sandals " +
        "slippers shirt shirts tshirt jeans dress kurta saree jacket bag bags backpack watch watches smartwatch " +
        "headphone headphones earphone earphones earbuds headset wireless bluetooth speaker speakers laptop " +
        "laptops notebook tablet tablets tv television monitor camera printer fridge refrigerator washing machine " +
        "microwave cooker kettle fan heater trimmer dryer iron bottle toy toys book books");

    internal static bool IsName(string word) =>
        !Colours.Contains(word) && !Shades.Contains(word) && !Noise.Contains(word);

    internal static bool IsAccessory(string word) => Accessories.Contains(word);

    internal static IEnumerable<string> ColoursIn(string[] words)
    {
        var known = words.Any(Colours.Contains) ? Colours : Shades;
        return words.Where(known.Contains).Distinct().Order(StringComparer.Ordinal);
    }

    // An edition or accessory word. Accessories count in the plural too, so "covers" is read as "cover".
    internal static string? Marker(string word, HashSet<string> titleEditions)
    {
        if (Editions.Contains(word) || titleEditions.Contains(word)) return word;
        string[] forms = [word, WithoutEnding(word, "s"), WithoutEnding(word, "es")];
        return forms.FirstOrDefault(Accessories.Contains);
    }

    private static string WithoutEnding(string word, string ending) =>
        word.EndsWith(ending, StringComparison.Ordinal) ? word[..^ending.Length] : word;

    private static FrozenSet<string> Words(string list) => list.Split(' ').ToFrozenSet(StringComparer.Ordinal);
}
