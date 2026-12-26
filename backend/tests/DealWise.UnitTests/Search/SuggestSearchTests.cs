using DealWise.Application.Search;

namespace DealWise.UnitTests.Search;

public sealed class SuggestSearchTests
{
    private sealed class Helper(string? answer) : ISpellingHelper
    {
        public int Calls { get; private set; }

        public Task<string?> SuggestAsync(string text, CancellationToken token)
        {
            Calls++;
            return Task.FromResult(answer);
        }
    }

    private static Task<string?> Ask(string input, Helper helper) =>
        new SuggestSearch([helper]).ExecuteAsync(input, default);

    [Fact]
    public async Task Suggests_a_different_product_name() =>
        Assert.Equal("Samsung Galaxy S25", await Ask("samsng galxy s25", new Helper(" Samsung Galaxy S25 ")));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Samsng Galxy S25")]
    [InlineData("256 GB")]
    [InlineData("<b>Galaxy</b>")]
    [InlineData("https://example.com/galaxy")]
    public async Task Unusable_answers_are_ignored(string? answer) =>
        Assert.Null(await Ask("samsng galxy s25", new Helper(answer)));

    [Theory]
    [InlineData("https://www.amazon.in/dp/B0TEST0001")]
    [InlineData("amazon.in/Galaxy/dp/B0TEST0001")]
    [InlineData("me@example.com galaxy")]
    [InlineData("galaxy 9876543210")]
    public async Task Links_and_personal_text_are_never_sent(string input)
    {
        var helper = new Helper("Galaxy");
        Assert.Null(await Ask(input, helper));
        Assert.Equal(0, helper.Calls);
    }

    [Fact]
    public async Task Works_without_a_helper() =>
        Assert.Null(await new SuggestSearch([]).ExecuteAsync("galxy", default));
}
