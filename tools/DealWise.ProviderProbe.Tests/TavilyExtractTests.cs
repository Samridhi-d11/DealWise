using System.Text.Json;
using Xunit;

namespace DealWise.ProviderProbe.Tests;

public sealed class TavilyExtractTests
{
    [Fact]
    public void Reports_partial_results_without_assigning_a_price_to_other_pages()
    {
        var data = JsonSerializer.SerializeToElement(new
        {
            results = new[]
            {
                new { url = TavilyExtract.Pages[0], raw_content = "S25 Mint\n₹61,000" },
                new { url = "https://other.example", raw_content = "₹99,000" }
            },
            failed_results = new[] { new { url = TavilyExtract.Pages[1] } }
        });
        var report = TavilyExtract.Report(data);
        Assert.Contains("₹61,000", report);
        Assert.DoesNotContain("₹99,000", report);
        Assert.Contains("Extraction failed", report);
        Assert.Contains("No matching page", report);
    }

    [Fact]
    public void Marks_empty_content_as_missing_evidence()
    {
        var data = JsonSerializer.SerializeToElement(new
        {
            results = new[] { new { url = TavilyExtract.Pages[0], raw_content = "" } }
        });
        Assert.Contains("No price or variant evidence", TavilyExtract.Report(data));
    }
}
