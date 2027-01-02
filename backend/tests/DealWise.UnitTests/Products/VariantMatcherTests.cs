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
        ProductText[] titles = [ProductText.Parse("Dewleaf Serum 30 ml"),
            ProductText.Parse("Dewleaf Serum 30 ml Pack of 2")];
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
            ProductText.Parse("Samsung Galaxy S25 Mint 12 GB RAM 256 GB"),
            ProductText.Parse("Samsung Galaxy S25 Mint")];
        Assert.Equal(["Mint · 128 GB", "Mint · 256 GB"], VariantMatcher.Choices(wanted, titles).Select(c => c.Label));
        Assert.Empty(VariantMatcher.Choices(wanted, titles[1..]));
        Assert.Equal("Mint · 12 GB RAM · 256 GB", VariantMatcher.Resolve(wanted, titles[1..]).Label);
    }

    [Theory]
    [InlineData("Aster N5 5G (Mint, 256 GB)", "Mint · 256 GB · 5G")]
    [InlineData("Kesar Saffron 5 g", "5 g")]
    [InlineData("Kesar Saffron 0.5g", "0.5 g")]
    public void Mobile_network_is_not_a_weight(string title, string label) =>
        Assert.Equal(label, ProductText.Parse(title).Attributes.Label);

    [Theory]
    [InlineData("Samsung Galaxy S25", "Screen Guard for Samsung Galaxy S25")]
    [InlineData("Samsung Galaxy S25", "Samsung Galaxy S25 Back Covers")]
    [InlineData("Samsung Galaxy S25", "Samsung Galaxy S25 Cases (Pack of 2)")]
    [InlineData("Samsung Galaxy S25", "Samsung Galaxy S25 Leather Pouches")]
    [InlineData("Samsung Galaxy S25", "Spigen Rugged Armor for Samsung Galaxy S25")]
    [InlineData("Google Pixel 9 Pro", "Google Pixel 9 Pro XL")]
    [InlineData("Samsung Galaxy Z 6", "Samsung Galaxy Z Fold 6")]
    [InlineData("OnePlus Nord 4", "OnePlus Nord CE 4")]
    [InlineData("Redmi 13", "Redmi Note 13")]
    [InlineData("Realme GT 6", "Realme GT Neo 6")]
    [InlineData("Moto G85", "Motorola Moto G85 Power 5G")]
    [InlineData("Galaxy Watch 8", "Samsung Galaxy Watch 8 Classic")]
    [InlineData("boAt Airdopes 141 black", "Buy boAt Airdopes 141 ANC TWS in Ear Earbuds with 32 dB ANC, "
        + "42 Hrs Playback, USB Type-C Port & IPX5, Gunmetal Black at Reliance Digital")]
    [InlineData("boAt Airdopes 141", "boAt Airdopes 141 Gen 2, 4 Mics ENx Tech, 48H Battery")]
    [InlineData("boAt Airdopes 141 ANC", "boAt Airdopes 141 TWS Earbuds with 42H Playtime (Bold Black)")]
    [InlineData("boAt Airdopes 141 Gen 2", "boAt Airdopes 141 Gen 3")]
    [InlineData("Motorola Edge 50", "Motorola Edge 50 Fusion 5G")]
    [InlineData("Samsung Galaxy M15", "Samsung Galaxy M15 5G Prime Edition")]
    [InlineData("Moto G85 Power", "Motorola Moto G85")]
    [InlineData("Moto G85 Power", "Motorola Moto G85 with Long Lasting Power")]
    [InlineData("Vivo V50", "Vivo V50 e")]
    [InlineData("Nothing Phone 3", "Nothing Phone (3) a")]
    [InlineData("OnePlus 13", "OnePlus 13 R")]
    [InlineData("AirPods Pro", "Charging Case for Apple AirPods Pro")]
    [InlineData("AirPods Pro", "Silicone Cover for AirPods Pro with Charging Case")]
    [InlineData("iPhone 16", "Matte Skin for iPhone 16")]
    [InlineData("iPhone 16 128GB Ultramarine", "Apple iPhone 16 (Teal, 128 GB)")]
    [InlineData("Dove Soap 100g pack of 2", "Dove Soap 100g x 4")]
    public void Accessories_and_sibling_models_are_other_products(string query, string title) =>
        Assert.Equal(VariantMatch.Different,
            VariantMatcher.Compare(ProductText.Parse(query), ProductText.Parse(title)));

    [Theory]
    [InlineData("Spigen Rugged Armor for Samsung Galaxy S25", "Spigen Rugged Armor for Samsung Galaxy S25 Black")]
    [InlineData("Campus Runner Shoes", "Campus Runner Shoes for Men")]
    [InlineData("Samsung Galaxy S25", "Samsung Galaxy S25 for Gaming, Samsung Galaxy AI S25")]
    [InlineData("Samsung Galaxy S25 cover", "Samsung Galaxy S25 Covers")]
    [InlineData("Adidas Tee XL", "Adidas Tee XL")]
    [InlineData("iPhone 16 128GB", "Apple iPhone 16 128GB (Without Charger)")]
    [InlineData("Galaxy S25", "Samsung Galaxy S25 without Adapter and Cable, 50MP Camera")]
    [InlineData("AirPods Pro", "Apple AirPods Pro with MagSafe Charging Case (USB-C)")]
    [InlineData("AirPods Pro", "Apple AirPods Pro with MagSafe Case")]
    [InlineData("boAt Airdopes 141", "boAt Airdopes 141 Earbuds with 42H Playtime, Charging Case")]
    [InlineData("boAt Airdopes 141 ANC", "boAt Airdopes 141 ANC TWS in Ear Earbuds, Gunmetal Black")]
    [InlineData("boAt Airdopes ANC 141", "boAt Airdopes 141 ANC TWS in Ear Earbuds")]
    [InlineData("boAt Airdopes 141 Gen 2", "boAt Airdopes 141 Gen 2, 4 Mics ENx Tech")]
    [InlineData("Orbit Buds 3", "Orbit Buds 3 Earbuds with 32 dB ANC, IPX5, ANC Mode")]
    [InlineData("OnePlus 13", "OnePlus 13 5G with Snapdragon 8 Elite")]
    [InlineData("iQOO Neo 9", "iQOO Neo 9 5G, Snapdragon 8 Gen 2 Processor")]
    [InlineData("Minimalist Serum 30ml", "Minimalist Serum for Oily Skin 30 ml")]
    [InlineData("Vivo V50e", "Vivo V50 e")]
    [InlineData("Moto G85 Power", "Motorola Moto G85 Power")]
    [InlineData("Orbit X2", "Orbit X2 Power Bank")]
    [InlineData("Galaxy S25 Black", "Samsung Galaxy S25 Midnight Black")]
    public void The_named_product_still_matches(string query, string title) =>
        Assert.Equal(VariantMatch.Exact, VariantMatcher.Compare(ProductText.Parse(query), ProductText.Parse(title)));

    [Theory]
    [InlineData("Redmi 13 5G", "Redmi 13 4G", VariantMatch.Different)]
    [InlineData("Redmi 13 4G", "Redmi 13 5G", VariantMatch.Different)]
    [InlineData("Redmi 13 5G", "Redmi 13", VariantMatch.Exact)]
    [InlineData("Redmi 13 4G", "Redmi 13", VariantMatch.Uncertain)]
    [InlineData("Redmi 13 5G", "Redmi 13 (5G, 4G, 3G)", VariantMatch.Exact)]
    public void The_mobile_network_is_part_of_identity(string query, string title, VariantMatch expected) =>
        Assert.Equal(expected, VariantMatcher.Compare(ProductText.Parse(query), ProductText.Parse(title)));

    [Fact]
    public void Titles_with_different_networks_ask_the_user_to_choose()
    {
        var wanted = ProductText.Parse("Redmi 13");
        ProductText[] titles = [ProductText.Parse("Redmi 13 4G"), ProductText.Parse("Redmi 13 5G")];
        Assert.Equal(["4G", "5G"], VariantMatcher.Choices(wanted, titles).Select(c => c.Label));
        Assert.Equal("NETWORK=4G", VariantMatcher.Resolve(wanted, titles[..1]).Key);
        // Products saved before networks were compared keep their key.
        Assert.Equal(string.Empty, VariantMatcher.Resolve(wanted, titles[1..]).Key);
    }

    [Theory]
    [InlineData("Redmi 13 (8GB + 128GB)", "8 GB RAM · 128 GB")]
    [InlineData("Redmi 13 8GB+128GB", "8 GB RAM · 128 GB")]
    [InlineData("Redmi 13 8+128GB", "8 GB RAM · 128 GB")]
    [InlineData("Redmi 13 8/128 GB", "8 GB RAM · 128 GB")]
    [InlineData("Redmi 13 8GB RAM + 128GB", "8 GB RAM · 128 GB")]
    [InlineData("Asus Vivobook 32GB 1TB SSD", "32 GB RAM · 1 TB")]
    [InlineData("Asus Vivobook 64 GB 1024 GB", "64 GB RAM · 1 TB")]
    [InlineData("Lumo Z1 64GB expandable up to 1TB", "64 GB")]
    [InlineData("Lumo Z1 64GB 128GB", "64 GB")]
    [InlineData("Orbit Water Bottle 1000 ml", "1 l")]
    [InlineData("Orbit Water Bottle 1 Litre", "1 l")]
    [InlineData("Orbit Water Bottle 1.5L", "1.5 l")]
    [InlineData("Orbit Water Bottle 0.5 ltr", "500 ml")]
    [InlineData("Kesar Almonds 1000 gm", "1 kg")]
    [InlineData("Kesar Almonds 0.25 kg", "250 g")]
    [InlineData("Kesar Almonds 200 grams", "200 g")]
    [InlineData("Orbit Water Bottle 1,500 ml", "1.5 l")]
    [InlineData("Dell Laptop 32 GB DDR5 RAM 1 TB SSD", "32 GB RAM · 1 TB")]
    [InlineData("Dell Laptop 32GB LPDDR5X 1TB SSD", "32 GB RAM · 1 TB")]
    [InlineData("Nike Shoes 9 UK", "Size 9")]
    [InlineData("Nike Shoes India 10 UK 9", "Size 9")]
    [InlineData("Colgate Toothpaste 200g x 2", "200 g · Pack of 2")]
    [InlineData("Colgate Toothpaste 2 x 200 g", "200 g · Pack of 2")]
    [InlineData("Colgate Toothpaste (Pack of 2 x 200 g)", "200 g · Pack of 2")]
    [InlineData("Colgate Toothpaste 200g, Twin Pack", "200 g · Pack of 2")]
    [InlineData("Dove Soap 100g (Buy 4 Get 1 Free)", "100 g · Pack of 5")]
    [InlineData("Orbit X2 Mint", "Mint")]
    [InlineData("iPhone 16 128 GB, Ultramarine", "Ultramarine · 128 GB")]
    [InlineData("iPhone 16 Pro Natural Titanium", "Natural Titanium")]
    [InlineData("iPhone 6 Rose Gold", "Rose Gold")]
    public void Sizes_read_the_same_in_every_spelling(string title, string label) =>
        Assert.Equal(label, ProductText.Parse(title).Attributes.Label);

    [Fact]
    public void Named_colours_are_offered_as_a_choice()
    {
        ProductText[] titles = [ProductText.Parse("iPhone 16 Ultramarine"), ProductText.Parse("iPhone 16 Teal")];
        Assert.Equal(["Teal", "Ultramarine"], VariantMatcher.Choices(ProductText.Parse("iPhone 16"), titles)
            .Select(c => c.Label));
    }

    [Fact]
    public void A_plus_in_the_model_name_is_kept()
    {
        var phone = ProductText.Parse("iPhone 8+ 128GB");
        Assert.Equal(("iPhone 8 Plus", "128 GB"), (phone.Name, phone.Attributes.Label));
        Assert.Equal("Samsung Galaxy Z Fold 6", ProductText.Parse("samsung galaxy z fold 6 5g").Name);
    }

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

    [Theory]
    [InlineData("Stride Dash UK 9", "Stride Dash Running Shoes UK 9", true)]
    [InlineData("Airdopes 141", "boAt Airdopes 141 Earbuds", true)]
    [InlineData("Galaxy Buds 3", "Galaxy Buds", false)]
    [InlineData("Galaxy Buds Core", "Galaxy Buds", false)]
    [InlineData("Aster N5", "Aster N5 X2", false)]
    public void A_reworded_search_is_told_from_another_product(string search, string saved, bool expected)
    {
        var (one, two) = (ProductText.Parse(search), ProductText.Parse(saved));
        Assert.Equal(expected, one.IsRewordingOf(two.ProductKey));
        Assert.Equal(expected, two.IsRewordingOf(one.ProductKey));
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
