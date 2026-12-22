using DealWise.Application.Search;
using DealWise.Domain.Products;

namespace DealWise.UnitTests.Search;

public sealed class QuoteEvidenceTests
{
    // Synthetic text in the one-line layout a store page can arrive in.
    private const string Page = "Aster Variant: 128 GB + 8 GB 49,999 ₹39,999 1 left 256 GB + 8 GB 69,999 ₹45,999 Visit store " +
        "Aster N5 5G Fast (Onyx Black, 256 GB) (8 GB RAM) 4.6 | 5,418 30% 69,999 ₹45,999 +₹299 Fee Buy at ₹43,199 " +
        "Similar: Aster N5 Ultra (Black, 256 GB) (8 GB RAM) ₹88,000 Aster N5 (Black, 128 GB) (8 GB RAM) ₹39,999";
    private const string Title = "Aster N5 5g (onyx Black, 256 Gb)";
    private static readonly ProductText Wanted = ProductText.Parse("Aster N5 5G Black 8GB 256GB");
    private static readonly ProductText Listing = ProductText.Parse("Aster N5 5G (Black, 256 GB Storage, 8 ...");

    [Fact]
    public void The_page_decides_between_two_quotes_and_confirms_the_variant()
    {
        var proof = Find(Page, (Title, 35999), (Title, 45999))!;
        Assert.Equal(45999, proof.Price);
        Assert.Equal(VariantMatch.Exact, VariantMatcher.Compare(Wanted, proof.Text));
    }

    [Theory]
    [InlineData(39999)]
    [InlineData(43000)]
    [InlineData(88000)]
    [InlineData(299)]
    public void A_price_the_page_does_not_show_for_this_variant_is_refused(int price) =>
        Assert.Null(Find(Page, (Title, price)));

    [Fact]
    public void Without_a_page_only_one_complete_quote_counts()
    {
        const string complete = "Aster N5 Black 8 GB RAM 256 GB";
        Assert.Equal(45999, Find(null, (complete, 45999))!.Price);
        Assert.Null(Find(null, (Title, 45999)));
        Assert.Null(Find(null, (complete, 45999), (Title, 35999)));
        Assert.Null(Find(null, ("Aster N5 Ultra Black 8 GB RAM 256 GB", 45999)));
        Assert.Null(Find(Page));
    }

    private static QuoteEvidence.Proof? Find(string? page, params (string Title, decimal Price)[] quotes) =>
        QuoteEvidence.Find(Wanted, Listing, quotes.Select(q => new StoreQuote(1, q.Title, q.Price)), page);
}
