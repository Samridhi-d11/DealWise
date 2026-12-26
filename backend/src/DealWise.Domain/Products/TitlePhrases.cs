using System.Globalization;
using System.Text.RegularExpressions;

namespace DealWise.Domain.Products;

// Rewrites phrases whose words mean something else on their own, before a title is split into words.
// The text is lower case, has single spaces and starts and ends with one.
internal static partial class TitlePhrases
{
    private const string Units = "(?:ml|l|ltrs?|lit(?:re|er)s?|g|gms?|grams?|kgs?)";
    private const string Parts = "(?:charger|charging|adapter|cable|case|cover|strap|stand)s?";

    public static string Simplify(string text)
    {
        text = MissingPart().Replace(text, " ");
        text = OwnCase().Replace(text, "$1");
        // Skin is an accessory for a phone, but not in a skincare title.
        if (Skincare().IsMatch(text)) text = Skin().Replace(text, string.Empty);
        text = NamedPack().Replace(text, m => m.Groups[1].Value == "triple" ? "pack of 3" : "pack of 2");
        text = FreeItems().Replace(text, m =>
            string.Create(CultureInfo.InvariantCulture, $"pack of {Count(m, 1) + Count(m, 2)}"));
        text = TimesAfter().Replace(text, "$1 pack of $2");
        text = TimesBefore().Replace(text, "pack of $1 ");
        text = SpacedSuffix().Replace(text, "$1$2$3$4");
        return TwoWordColour().Replace(text, m => m.Value.Replace(' ', '-'));
    }

    private static int Count(Match match, int group) =>
        int.Parse(match.Groups[group].Value, CultureInfo.InvariantCulture);

    // "Without charger" describes a phone, not a charger.
    [GeneratedRegex($@"(?<=\s)without\s(?:\S+\s)??{Parts}(?:\s(?:(?:and|or)\s)?{Parts})*(?=\s)")]
    private static partial Regex MissingPart();
    // Earbuds are sold with their own case.
    [GeneratedRegex(@"(?<=\s)(with\s(?:\S+\s){0,6}?)(?:(?:magsafe|wireless)\s)?(?:charging|magsafe)\scase\s(?=\S|$)")]
    private static partial Regex OwnCase();
    [GeneratedRegex(@"\s(?:serum|moisturi[sz]er|cream|lotion|cleanser|wash"
        + @"|sunscreen|soap|toner|gel|spf|scrub|mask|oil)\s")]
    private static partial Regex Skincare();
    [GeneratedRegex(@"(?<=\s)skin\s")]
    private static partial Regex Skin();
    [GeneratedRegex(@"(?<=\s)(twin|double|triple)\spack(?=\s)")]
    private static partial Regex NamedPack();
    [GeneratedRegex(@"(?<=\s)buy\s(\d{1,2})\sget\s(\d{1,2})(?:\sfree)?(?=\s)")]
    private static partial Regex FreeItems();
    [GeneratedRegex($@"(?<=\s)(\d[\d.]*\s?{Units})\sx\s?(\d{{1,2}})(?=\s)")]
    private static partial Regex TimesAfter();
    [GeneratedRegex($@"(?<=\s)(\d{{1,2}})\s?x\s?(?=\d[\d.]*\s?{Units}\s)")]
    private static partial Regex TimesBefore();
    // Stores write both "V50e" and "V50 e".
    [GeneratedRegex(@"(?<=\s)([a-z]+\d{1,4})\s([ert])(?=\s)(?!\sshirt)"
        + @"|(?<=\s(?:phone|oneplus|pixel|iphone|nord)\s)(\d{1,2})\s([aert])(?=\s)")]
    private static partial Regex SpacedSuffix();
    [GeneratedRegex(@"(?<=\s)(?:rose\sgold|(?:natural|desert)\stitanium)(?=\s)")]
    private static partial Regex TwoWordColour();
}
