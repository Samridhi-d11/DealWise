using DealWise.Domain.Products;

namespace DealWise.UnitTests.Products;

public sealed class ComparableTests
{
    private static readonly Comparable Phone = Make(1, "Aster N5 5G Mint 12 GB RAM 256 GB", 40000);

    private static Comparable Make(long product, string title, decimal total) =>
        new(Guid.NewGuid(), product, ProductText.Parse(title).Attributes.Key, title, total);

    [Theory]
    [InlineData("Orbit X2 5G Black 12 GB RAM 256 GB", 32000, true)]
    [InlineData("Orbit X2 5G Black 12 GB RAM 256 GB", 48000, true)]
    [InlineData("Orbit X2 5G Black 12 GB RAM 256 GB", 48001, false)]
    [InlineData("Orbit X2 5G Black 8 GB RAM 256 GB", 40000, false)]
    [InlineData("Orbit X2 5G Black 256 GB", 40000, false)]
    [InlineData("Orbit Tab 5G 12 GB RAM 256 GB", 40000, false)]
    [InlineData("Orbit Book Laptop 12 GB RAM 256 GB", 40000, false)]
    [InlineData("Orbit X2 5G 12 GB RAM 256 GB Refurbished", 40000, false)]
    [InlineData("Orbit X2 12 GB RAM 256 GB", 40000, false)]
    public void Compares_only_the_same_kind_and_specification(string title, int total, bool expected) =>
        Assert.Equal(expected, Phone.Matches(Make(2, title, total)));

    [Fact]
    public void Never_suggests_the_same_product_in_another_colour() =>
        Assert.False(Phone.Matches(Make(1, "Aster N5 5G Black 12 GB RAM 256 GB", 40000)));

    [Fact]
    public void Needs_a_specification_to_compare() =>
        Assert.False(Make(1, "Aster Earbuds", 1000).Matches(Make(2, "Orbit Earbuds", 1000)));

    [Theory]
    [InlineData("Aster N5 5G", ProductKind.Phone)]
    [InlineData("Aster Tab 5G", ProductKind.Tablet)]
    [InlineData("Case for Aster N5 5G smartphone", null)]
    [InlineData("Aster N5 5G with Watch", null)]
    [InlineData("Aster N5", null)]
    [InlineData("Dewleaf Niacinamide Serum 30 ml", ProductKind.Serum)]
    public void Reads_the_kind_from_the_title(string title, ProductKind? expected) =>
        Assert.Equal(expected, ProductKinds.Read(title));
}
