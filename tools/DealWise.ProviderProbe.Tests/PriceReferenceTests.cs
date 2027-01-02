using Xunit;

namespace DealWise.ProviderProbe.Tests;

public sealed class PriceReferenceTests
{
    private const string Target = "Samsung Galaxy S25 Mint 12GB RAM 256 GB";
    private static Deal Listing(string store, decimal? price, string title = Target) =>
        new(title, store, price, null, null, null, null, false);

    [Fact]
    public void Average_is_display_only_and_counts_each_other_store_once()
    {
        var missing = Listing("Reliance Digital", null);
        var reference = PriceReference.From([
            missing, Listing("Reliance Digital", 80000), Listing("Amazon.in", 60000),
            Listing("Amazon", 60000), Listing("Flipkart", 64000),
            Listing("Croma", 59000, "Samsung S25 Mint 12GB 128GB"),
            Listing("Samsung", 90000), Listing("Samsung.com", 85000)
        ]);
        Assert.Contains("₹62,000.00 average across 2 other stores", reference.Describe(missing));
        Assert.Null(missing.Price);
    }

    [Theory]
    [InlineData("Samsung Galaxy S25 5G")]
    [InlineData("Samsung Galaxy S25 Ultra 12GB 256GB Mint")]
    [InlineData("S25 12GB 256GB Mint refurbished")]
    [InlineData("S25 12GB 256GB Navy")]
    public void Ambiguous_or_wrong_variant_gets_no_average(string title)
    {
        var reference = PriceReference.From([Listing("Amazon", 60000), Listing("Flipkart", 64000)]);
        Assert.DoesNotContain("average", reference.Describe(Listing("Croma", null, title)));
    }

    [Fact]
    public void Single_merchant_cannot_supply_an_average()
    {
        var reference = PriceReference.From([Listing("Amazon", 60000), Listing("Amazon.in", 60000)]);
        Assert.DoesNotContain("average", reference.Describe(Listing("Croma", null)));
    }
}
