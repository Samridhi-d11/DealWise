using DealWise.Domain.Products;
using DealWise.Domain.Savings;

namespace DealWise.UnitTests.Savings;

public sealed class OfferCategoryTests
{
    private static readonly Offer Electronics = new()
    {
        MerchantId = 1, Code = "E", Title = "Fixture", Kind = OfferKind.BankInstant, EligibleKinds = "Phone,Laptop",
        Calculation = DiscountCalculation.Percentage, DiscountValue = 10, ValidFrom = DateTime.UnixEpoch,
        SourceUrl = "https://example.invalid"
    };

    [Theory]
    [InlineData(ProductKind.Phone, 1000)]
    [InlineData(ProductKind.Shoes, 0)]
    [InlineData(null, 0)]
    public void Only_known_listed_kinds_count(ProductKind? kind, int expected) =>
        Assert.Equal(expected, new OfferBook([Electronics], [], [], [])
            .EligibleAmount(Electronics, new Order(1, [new OrderLine(7, 1000, kind)], 0)));

    [Theory]
    [InlineData("Apple iPhone 16 128 GB Black", ProductKind.Phone)]
    [InlineData("Apple iPad 11 Tablet", ProductKind.Tablet)]
    public void Store_titles_name_the_kind(string title, ProductKind expected) =>
        Assert.Equal(expected, ProductKinds.Read(title));

    [Fact]
    public void Brand_spellings_are_kept() =>
        Assert.Equal("Apple iPhone 16", ProductText.Parse("apple iphone 16").Name);
}
