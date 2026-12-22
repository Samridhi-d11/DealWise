using System.Collections.Frozen;

namespace DealWise.Domain.Cards;

// One catalog entry per issued variant. Networks are supported options on that entry.
public sealed class CardVariant
{
    private readonly FrozenSet<string> names;
    private readonly FrozenSet<string> networks;

    public CardVariant(string issuerCode, string productCode, CardType type,
        IEnumerable<string> productNames, IEnumerable<string> networkCodes)
    {
        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type));
        }

        IssuerCode = Normalize(issuerCode);
        ProductCode = Normalize(productCode);
        Type = type;
        names = productNames.Select(Normalize).ToFrozenSet();
        networks = networkCodes.Select(Normalize).ToFrozenSet();
        if (names.Count == 0)
        {
            throw new ArgumentException("A product name is required.", nameof(productNames));
        }
    }

    public string IssuerCode { get; }
    public string ProductCode { get; }
    public CardType Type { get; }

    public bool SupportsNetwork(string? networkCode) =>
        !string.IsNullOrWhiteSpace(networkCode) && networks.Contains(Normalize(networkCode));

    public static CardVariant? Resolve(IEnumerable<CardVariant> catalog, string issuerCode,
        CardType type, string productName, string? networkCode = null)
    {
        var issuer = Normalize(issuerCode);
        var name = Normalize(productName);
        var matches = catalog.Where(card => card.IssuerCode == issuer && card.Type == type
            && card.names.Contains(name)
            && (networkCode is null || card.SupportsNetwork(networkCode)))
            .Take(2).ToArray();

        // Ambiguous aliases require a more specific selection.
        return matches.Length == 1 ? matches[0] : null;
    }

    private static string Normalize(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        return string.Join(' ', value.Split((char[]?)null,
            StringSplitOptions.RemoveEmptyEntries)).ToUpperInvariant();
    }
}
