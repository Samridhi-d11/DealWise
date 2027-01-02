using System.Globalization;
using System.Text;
using System.Text.Json;

namespace DealWise.ProviderProbe;

internal static class ShoppingReport
{
    public static string Format(JsonElement root, TimeSpan elapsed, DateTimeOffset received, bool organic = false)
    {
        if (root.ValueKind != JsonValueKind.Object || root.TryGetProperty("error", out _))
            throw new ProbeException("SerpApi returned an error. Check the dashboard for details.");

        if (!root.TryGetProperty(organic ? "organic_results" : "shopping_results", out var results) ||
            results.ValueKind != JsonValueKind.Array)
            throw new ProbeException("Shopping results absent. No comparison possible.");

        var deals = organic
            ? results.EnumerateArray().Select(Deal.ReadOrganic).OfType<Deal>().ToArray()
            : results.EnumerateArray().Select(Deal.Read).Where(RetailerScope.Accept).ToArray();
        var query = organic ? ShoppingSearch.OrganicQuery : ShoppingSearch.Query;
        var merchants = deals.Select(d => d.Merchant).Where(m => m != "(unknown)")
            .Distinct(StringComparer.OrdinalIgnoreCase).Count();
        var processed = root.TryGetProperty("search_metadata", out var metadata)
            ? Deal.Field(metadata, "processed_at") : null;

        var engine = organic ? "Google Search" : "Google Shopping";
        var excluded = results.GetArrayLength() - deals.Length;
        var report = new StringBuilder()
            .AppendLine($"SerpApi {engine} | {query} | {ShoppingSearch.Location}")
            .AppendLine($"Received {received:O} | Provider time {processed ?? "unknown"}")
            .AppendLine($"1 request | {elapsed.TotalMilliseconds:F0} ms | Check dashboard for credit usage")
            .AppendLine($"{deals.Length} candidates | {merchants} distinct source labels | {excluded} excluded")
            .AppendLine($"{deals.Count(d => d.Price.HasValue)} INR prices | " +
                $"{deals.Count(d => d.Url != null)} retailer URLs")
            .AppendLine($"{deals.Count(d => d.HasDetails)} detail tokens | No calls to stores or detail APIs")
            .AppendLine("Unverified candidates only. Exact variant, stock, PIN delivery and final totals unconfirmed.");

        var reference = PriceReference.From(deals);
        foreach (var deal in deals) AppendCandidate(report, deal, reference);
        return report.ToString();
    }

    private static void AppendCandidate(StringBuilder report, Deal deal, PriceReference reference)
    {
        var price = deal.Price is { } amount
            ? "INR " + amount.ToString("0.00", CultureInfo.InvariantCulture) : reference.Describe(deal);
        report.AppendLine()
            .AppendLine($"{deal.Merchant} | {price} | {deal.Title}")
            .AppendLine($"Rating {deal.Rating ?? "unknown"} | Reviews {deal.Reviews ?? "unknown"}")
            .AppendLine($"Delivery text {deal.Delivery ?? "unknown"} | Details token {deal.HasDetails}")
            .AppendLine(deal.Url ?? "No recognized retailer URL");
    }
}
