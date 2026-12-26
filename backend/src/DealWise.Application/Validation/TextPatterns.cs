namespace DealWise.Application.Validation;

// The same patterns are in frontend/src/shared/validation/text.ts. Change both together.
// The two joiners (200C and 200D) are invisible characters that Indian scripts need inside words.
internal static class TextPatterns
{
    private const string Letters = @"\p{L}\p{M}\u200C\u200D";

    internal const string PersonName = $@"^[{Letters} .'’\-]*\z";
    internal const string PlaceName = $@"^[{Letters} .,'’&()/\-]*\z";
    internal const string AddressText = $@"^[{Letters}\p{{N}} .,'‘’""“”/#&()+:;@_–\-]*\z";
    internal const string SingleLine = @"^[^\p{Cc}]*\z";
    internal const string Nickname = $@"^(?=.*\p{{L}})[{Letters} .'’\-]+\z";
    internal const string ListName = @"^(?=.*[\p{L}\p{N}])[^\p{Cc}]+\z";
    internal const string HasLetter = @"\p{L}";
    internal const string BlankOrHasLetter = @"^\s*\z|\p{L}";
    internal const string HasLetterOrNumber = @"[\p{L}\p{N}]";
    internal const string BlankOrHasLetterOrNumber = @"^\s*\z|[\p{L}\p{N}]";
    internal const string TwoCharacters = @"\S.*\S";
}
