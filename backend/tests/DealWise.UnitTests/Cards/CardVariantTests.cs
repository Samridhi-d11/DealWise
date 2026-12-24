using DealWise.Domain.Cards;

namespace DealWise.UnitTests.Cards;

public sealed class CardVariantTests
{
    private static readonly CardVariant Standard = new("sample", "shop-standard", CardType.Credit,
        ["Shop", "Shop Standard"], ["visa", "rupay"]);
    private static readonly CardVariant Plus = new("sample", "shop-plus", CardType.Credit,
        ["Shop", "Shop Plus"], ["visa"]);

    [Fact]
    public void Issuer_and_type_separate_identical_names()
    {
        var debit = new CardVariant("sample", "shop-debit", CardType.Debit, ["Shop"], []);
        var other = new CardVariant("other", "shop-standard", CardType.Credit, ["Shop"], []);
        CardVariant[] cards = [Standard, debit, other];
        Assert.Same(debit, CardVariant.Resolve(cards, "sample", CardType.Debit, "Shop"));
        Assert.Same(Standard, CardVariant.Resolve(cards, " SAMPLE ", CardType.Credit, "shop"));
        Assert.Null(CardVariant.Resolve(cards, "partner", CardType.Credit, "Shop"));
    }

    [Theory]
    [InlineData("Visa")]
    [InlineData(" RuPay ")]
    [InlineData(null)]
    public void Network_choices_preserve_the_same_product(string? network)
    {
        Assert.Same(Standard, CardVariant.Resolve([Standard, Plus], "sample",
            CardType.Credit, " shop  STANDARD ", network));
    }

    [Fact]
    public void Does_not_guess_a_variant_or_network()
    {
        Assert.Null(CardVariant.Resolve([Plus, Standard], "sample", CardType.Credit, "Shop"));
        Assert.Null(CardVariant.Resolve([Plus], "sample", CardType.Credit, "Shop", "rupay"));
        Assert.Null(CardVariant.Resolve([Plus], "sample", CardType.Credit, "Sho"));
        Assert.False(Standard.SupportsNetwork(null));
        Assert.False(Standard.SupportsNetwork("unknown"));
    }

    [Fact]
    public void Invalid_catalog_data_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => new CardVariant("sample", "x", CardType.Debit, [], []));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new CardVariant("sample", "x", (CardType)0, ["Shop"], []));
    }
}
