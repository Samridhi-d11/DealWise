using System.Net.Http.Json;
using DealWise.Application.PostalCodes;
using DealWise.Infrastructure.Search;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DealWise.Infrastructure.PostalCodes;

public sealed class PostalCodeClient(
    HttpClient client, IOptions<PostalCodeOptions> options, ILogger<PostalCodeClient> logger)
    : IPostalCodeProvider
{
    private const int MaximumSuggestions = 100, LongestName = 100;

    private sealed record Office(string? Name, string? State, string? District, string? Pincode);
    private sealed record Reply(string? Status, Office?[]? PostOffice);

    public async Task<PostalCodeResult?> LookupAsync(string pin, CancellationToken token)
    {
        if (!options.Value.Enabled) return null;
        try
        {
            using var response = await client.GetAsync(pin, token);
            response.EnsureSuccessStatusCode();
            var replies = await response.Content.ReadFromJsonAsync<Reply?[]>(token);
            if (replies is not [{ } reply]) return null;
            if (reply.Status == "Error" && reply.PostOffice is null)
                return new PostalCodeResult(pin, null, null, []);
            if (reply.Status != "Success" || reply.PostOffice is not { Length: > 0 } entries) return null;
            var offices = entries.OfType<Office>().Where(o => o.Pincode == pin).ToArray();
            if (offices.Length == 0) return null;
            return new PostalCodeResult(pin, Unique(offices.Select(o => o.State)),
                Unique(offices.Select(o => o.District)),
                Clean(offices.Select(o => o.Name)).Take(MaximumSuggestions).ToArray());
        }
        catch (Exception error) when (error is NotSupportedException || ProviderFailure.IsExpected(error, token))
        {
            // The request address ends in the shopper's PIN code, so only the kind of failure is logged.
            logger.LogWarning("Postal code lookup failed: {Reason}", error.GetType().Name);
            return null;
        }
    }

    private static IEnumerable<string> Clean(IEnumerable<string?> values) =>
        values.OfType<string>().Select(s => s.Trim())
            .Where(s => s.Length is > 0 and <= LongestName && !s.Any(char.IsControl))
            .Distinct(StringComparer.OrdinalIgnoreCase);

    private static string? Unique(IEnumerable<string?> values) =>
        Clean(values).Take(2).ToArray() is [var value] ? value : null;
}
