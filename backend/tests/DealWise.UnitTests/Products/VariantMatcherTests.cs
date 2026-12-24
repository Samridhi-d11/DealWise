using DealWise.Domain.Products;

namespace DealWise.UnitTests.Products;

public sealed class VariantMatcherTests
{
    private const string Phone = "Samsung Galaxy S25 Mint 12GB 256 GB";

    [Theory]
    [InlineData("Samsung Galaxy S25 5G (Mint, 12 GB RAM, 256 GB Storage)", VariantMatch.Exact)]
    [InlineData("SAMSUNG Galaxy S25 5G Mint 256 GB  12 GB RAM", VariantMatch.Exact)]
    [InlineData("samsung-galaxy-s25-mint-256-gb-12-gb-ram", VariantMatch.Exact)]
    [InlineData("Samsung Galaxy S25 5G (Mint, 256 GB)", VariantMatch.Uncertain)]
    [InlineData("Samsung Galaxy S25 5G Smartphone", VariantMatch.Uncertain)]
    [InlineData("Samsung Galaxy S25 5G (Mint, 12 GB RAM, 128 GB)", VariantMatch.Different)]
    [InlineData("Samsung Galaxy S25 (Navy, 12 GB RAM, 256 GB)", VariantMatch.Different)]
    [InlineData("Samsung Galaxy S25+ (Mint, 12 GB RAM, 256 GB)", VariantMatch.Different)]
    [InlineData("Samsung Galaxy S25 Ultra Mint 12 GB RAM 256 GB", VariantMatch.Different)]
    [InlineData("Samsung Galaxy S24 Mint 12 GB RAM 256 GB", VariantMatch.Different)]
    [InlineData("Renewed Samsung Galaxy S25 Mint 12 GB RAM 256 GB", VariantMatch.Different)]
    [InlineData("Case for Samsung Galaxy S25 Mint 12GB 256GB", VariantMatch.Different)]
    public void Phone_titles_match_only_the_exact_variant(string title, VariantMatch expected) =>
        Assert.Equal(expected, VariantMatcher.Compare(ProductText.Parse(Phone), ProductText.Parse(title)));

    [Theory]
    [InlineData("Campus Runner Shoes UK 9", "Campus Runner Shoes for Men - UK-9", VariantMatch.Exact)]
    [InlineData("Campus Runner Shoes UK 9", "Campus Runner Shoes size 10", VariantMatch.Different)]
    [InlineData("Campus Runner Shoes UK 9", "Campus Runner Shoes", VariantMatch.Uncertain)]
    [InlineData("Minimalist Niacinamide Serum 30ml", "Minimalist Niacinamide Serum, 30 ml", VariantMatch.Exact)]
    [InlineData("Minimalist Niacinamide Serum 30ml", "Minimalist Niacinamide Serum 50 ml", VariantMatch.Different)]
    [InlineData("Nivea Soft Cream 200ml pack of 2", "Nivea Soft Cream 200 ml (Pack of 2)", VariantMatch.Exact)]
    [InlineData("Nivea Soft Cream 200ml pack of 2", "Nivea Soft Cream 200 ml", VariantMatch.Uncertain)]
    [InlineData("Sony WH-1000XM5", "Sony WH-1000XM5 Headphones Black", VariantMatch.Exact)]
    [InlineData("Sony WH-1000XM5", "Sony WH-1000XM4 Headphones", VariantMatch.Different)]
    public void Sizes_and_packs_are_part_of_identity(string query, string title, VariantMatch expected) =>
        Assert.Equal(expected, VariantMatcher.Compare(ProductText.Parse(query), ProductText.Parse(title)));

    [Fact]
    public void A_pack_is_never_merged_with_a_single_item()
    {
        var wanted = ProductText.Parse("Dewleaf Serum 30 ml");
        ProductText[] titles = [ProductText.Parse("Dewleaf Serum 30 ml"), ProductText.Parse("Dewleaf Serum 30 ml Pack of 2")];
        Assert.Equal(["30 ml · Pack of 1", "30 ml · Pack of 2"],
            VariantMatcher.Choices(wanted, titles).Select(c => c.Label));
        var single = ProductText.Parse("Dewleaf Serum 30 ml pack of 1");
        Assert.Equal(VariantMatch.Exact, VariantMatcher.Compare(single, titles[0]));
        Assert.Equal(VariantMatch.Different, VariantMatcher.Compare(single, titles[1]));
        Assert.Equal("30 ml", VariantMatcher.Resolve(single, titles[..1]).Label);
        Assert.Equal("30 ml", VariantMatcher.Resolve(wanted, titles[..1]).Label);
        Assert.Equal("30 ml · Pack of 2", VariantMatcher.Resolve(wanted, titles[1..]).Label);
    }

    [Fact]
    public void Disagreement_on_an_open_attribute_asks_the_user_to_choose()
    {
        var wanted = ProductText.Parse("Samsung Galaxy S25 Mint");
        ProductText[] titles = [ProductText.Parse("Samsung Galaxy S25 Mint 12 GB RAM 128 GB"),
            ProductText.Parse("Samsung Galaxy S25 Mint 12 GB RAM 256 GB"), ProductText.Parse("Samsung Galaxy S25 Mint")];
        Assert.Equal(["Mint · 128 GB", "Mint · 256 GB"], VariantMatcher.Choices(wanted, titles).Select(c => c.Label));
        Assert.Empty(VariantMatcher.Choices(wanted, titles[1..]));
        Assert.Equal("Mint · 12 GB RAM · 256 GB", VariantMatcher.Resolve(wanted, titles[1..]).Label);
    }

    [Theory]
    [InlineData("Aster N5 5G (Mint, 256 GB)", "Mint · 256 GB")]
    [InlineData("Kesar Saffron 5 g", "5 g")]
    [InlineData("Kesar Saffron 0.5g", "0.5 g")]
    public void Mobile_network_is_not_a_weight(string title, string label) =>
        Assert.Equal(label, ProductText.Parse(title).Attributes.Label);

    [Fact]
    public void Word_order_does_not_change_the_product_key()
    {
        var one = ProductText.Parse("Galaxy S25 Samsung mint 256gb");
        var two = ProductText.Parse("samsung galaxy s25 (256 GB, Mint)");
        Assert.Equal(one.ProductKey, two.ProductKey);
        Assert.Equal(one.Attributes.Key, two.Attributes.Key);
        Assert.Equal("Samsung Galaxy S25", two.Name);
        Assert.False(ProductText.Parse("256gb mint for the").IsUsable);
    }

    [Fact]
    public void Ranking_skips_unknown_totals_and_repeated_stores()
    {
        (long Store, decimal? Total)[] offers = [(1, 500), (1, 450), (2, null), (3, 470), (4, 460), (5, 900)];
        var ranked = OfferRanking.Rank(offers, o => o.Store, o => o.Total);
        Assert.Equal([450m, 460m, 470m], ranked.Select(o => o.Total!.Value));
        Assert.False(OfferRanking.HasWinner(1));
        Assert.True(OfferRanking.HasWinner(2));
    }
}
