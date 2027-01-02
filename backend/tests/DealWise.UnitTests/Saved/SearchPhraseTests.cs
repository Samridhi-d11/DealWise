using DealWise.Domain.Saved;

namespace DealWise.UnitTests.Saved;

public sealed class SearchPhraseTests
{
    [Theory]
    [InlineData("  Aster  N5\t256GB ", "aster n5 256gb")]
    [InlineData("https://www.amazon.in/dp/B0TEST0001?tag=me-21&ref=abc", "aster n5 mint 256 gb")]
    [InlineData("www.flipkart.com/x/p/itm1?pid=1", "aster n5 mint 256 gb")]
    [InlineData("Look: amazon.in/x/dp/B0TEST0001?tag=me", "aster n5 mint 256 gb")]
    [InlineData("aster n5 me@example.invalid", null)]
    [InlineData("aster n5 98765 43210", null)]
    [InlineData("4111-1111-1111-1111", null)]
    [InlineData("   ", null)]
    public void Keeps_only_product_words(string input, string? expected) =>
        Assert.Equal(expected, SearchPhrase.ForHistory(input, "Aster N5", "Mint · 256 GB"));

    [Fact]
    public void Drops_text_that_is_too_long_to_store() =>
        Assert.Null(SearchPhrase.ForHistory(new string('a', 201), "A", ""));
}
