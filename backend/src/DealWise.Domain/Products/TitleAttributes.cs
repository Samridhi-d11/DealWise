using System.Globalization;
using System.Text.RegularExpressions;

namespace DealWise.Domain.Products;

// Takes network, pack, size, memory, storage and quantity out of a title that TitlePhrases has simplified.
// Whatever is taken leaves the text, so a later step or the model name never reads it again.
internal sealed partial class TitleAttributes
{
    private const int GigabytesPerTerabyte = 1024;
    private const int UnitsPerLargeUnit = 1000;
    // Phones list RAM without a label. No current model ships with less than 32 GB of storage.
    private const int SmallestStorage = 32;
    // Laptops list RAM and storage side by side, as in "32GB 1TB". Storage is then at least four times the RAM.
    private const int StoragePerMemory = 4;

    private TitleAttributes(string title) => Remaining = title;

    public Dictionary<string, string> Found { get; } = [];
    public string Remaining { get; private set; }

    // The order matters: labelled values go before bare numbers that look the same.
    public static TitleAttributes Read(string title)
    {
        var attributes = new TitleAttributes(title);
        attributes.TakeNetwork();
        attributes.SeparatePluses();
        attributes.Take(PackSize(), VariantAttributes.Pack, FirstNumber);
        attributes.TakeSize();
        attributes.Take(MemorySize(), VariantAttributes.Memory, match => FirstGroup(match) + " GB");
        attributes.TakeLargeMemory();
        attributes.TakeCapacities();
        attributes.Take(Volume(), VariantAttributes.Quantity,
            match => Amount(match.Groups[1].Value, match.Groups[2].Value));
        return attributes;
    }

    // "5G" is a mobile network. "5 g" with a space is a weight. A 5G phone also lists the older networks.
    private void TakeNetwork()
    {
        var networks = MobileNetwork().Matches(Remaining).Select(m => m.Groups[1].Value).ToArray();
        if (networks.Contains("5")) Found[VariantAttributes.Network] = "5G";
        else if (networks.Contains("4")) Found[VariantAttributes.Network] = "4G";
        Remaining = MobileNetwork().Replace(Remaining, " ");
    }

    // "8GB + 128GB" lists two sizes. Any other plus belongs to the model, as in "S25+".
    private void SeparatePluses() =>
        Remaining = PlusSuffix().Replace(JoinedCapacity().Replace(Remaining, "$1 "), "$1 plus ");

    private void TakeSize()
    {
        Take(ShoeSize(), VariantAttributes.Size, FirstNumber);
        if (!Found.ContainsKey(VariantAttributes.Size)) Take(SizeBeforeUk(), VariantAttributes.Size, FirstNumber);
    }

    private void TakeLargeMemory() => Remaining = LargeMemory().Replace(Remaining, match =>
    {
        var (memory, storage, unit) = (match.Groups[1].Value, match.Groups[2].Value, match.Groups[3].Value);
        var gigabytes = Integer(storage) * (unit == "tb" ? GigabytesPerTerabyte : 1);
        if (gigabytes < StoragePerMemory * Integer(memory)) return match.Value;
        Found.TryAdd(VariantAttributes.Memory, memory + " GB");
        Found.TryAdd(VariantAttributes.Storage, CapacityOf(storage, unit));
        return " ";
    });

    private void TakeCapacities() => Remaining = Capacity().Replace(Remaining, match =>
    {
        var (size, unit) = (match.Groups[1].Value, match.Groups[2].Value);
        var isMemory = unit == "gb" && Integer(size) < SmallestStorage;
        Found.TryAdd(isMemory ? VariantAttributes.Memory : VariantAttributes.Storage, CapacityOf(size, unit));
        return " ";
    });

    // The first value of each attribute counts. Repeats are taken out as well.
    private void Take(Regex pattern, string name, Func<Match, string> read) =>
        Remaining = pattern.Replace(Remaining, match =>
        {
            Found.TryAdd(name, read(match));
            return " ";
        });

    private static string CapacityOf(string value, string unit)
    {
        var size = Integer(value);
        return unit == "gb" && size >= GigabytesPerTerabyte && size % GigabytesPerTerabyte == 0
            ? $"{size / GigabytesPerTerabyte} TB" : $"{value} {unit.ToUpperInvariant()}";
    }

    // One spelling for each amount, so "1000 ml", "1 l" and "1 litre" are the same size.
    private static string Amount(string value, string unit)
    {
        var isLarge = unit[0] is 'l' or 'k';
        var (small, large) = unit[0] is 'g' or 'k' ? ("g", "kg") : ("ml", "l");
        var amount = decimal.Parse(value, CultureInfo.InvariantCulture) * (isLarge ? UnitsPerLargeUnit : 1);
        return amount >= UnitsPerLargeUnit
            ? $"{Number(amount / UnitsPerLargeUnit)} {large}" : $"{Number(amount)} {small}";
    }

    private static string FirstNumber(Match match) =>
        Number(decimal.Parse(FirstGroup(match), CultureInfo.InvariantCulture));

    private static string FirstGroup(Match match) =>
        match.Groups.Cast<Group>().Skip(1).First(group => group.Success).Value;

    private static int Integer(string value) => int.Parse(value, CultureInfo.InvariantCulture);

    private static string Number(decimal value) => value.ToString("0.#####", CultureInfo.InvariantCulture);

    [GeneratedRegex(@"(?<=\s)([2-5])g(?=\s)")]
    private static partial Regex MobileNetwork();
    [GeneratedRegex(@"(?<=\s)(\d{1,4}\s?(?:gb|tb))\s?\+\s?(?=\d{1,4}\s?(?:gb|tb)\s)")]
    private static partial Regex JoinedCapacity();
    [GeneratedRegex(@"(?<=\s)([a-z]*\d+[a-z]*)\s?\+(?=\s)")]
    private static partial Regex PlusSuffix();
    [GeneratedRegex(@"(?<=\s)(?:(?:pack|set)\sof\s(\d{1,3})|(\d{1,3})\s?(?:pack|pcs|pieces))(?=\s)")]
    private static partial Regex PackSize();
    [GeneratedRegex(@"(?<=\s)(?:uk|size)\s?(?:uk\s?)?(\d{1,2}(?:\.5)?)(?=\s)")]
    private static partial Regex ShoeSize();
    [GeneratedRegex(@"(?<=\s)(\d{1,2}(?:\.5)?)\s?uk(?=\s)")]
    private static partial Regex SizeBeforeUk();
    [GeneratedRegex(@"(?<=\s)(\d{1,2})\s?gb\s(?:ram|(?:lp)?ddr\w*(?:\sram)?)(?=\s)")]
    private static partial Regex MemorySize();
    [GeneratedRegex(@"(?<=\s)(32|36|48|64|96)\s?gb\s(\d{1,4})\s?(gb|tb)(?=\s)")]
    private static partial Regex LargeMemory();
    [GeneratedRegex(@"(?<=\s)(\d{1,4})\s?(gb|tb)(?=\s)")]
    private static partial Regex Capacity();
    [GeneratedRegex(@"(?<=\s)(\d{1,5}(?:\.\d{1,3})?)\s?(ml|l|ltrs?|lit(?:re|er)s?|g|gms?|grams?|kgs?)(?=\s)")]
    private static partial Regex Volume();
}
