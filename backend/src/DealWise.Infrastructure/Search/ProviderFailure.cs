using System.Text.Json;

namespace DealWise.Infrastructure.Search;

internal static class ProviderFailure
{
    // A lost connection, an error status, unreadable JSON or a timeout. A request the shopper cancelled is not a
    // provider failure and must keep propagating.
    internal static bool IsExpected(Exception error, CancellationToken token) =>
        error is HttpRequestException or JsonException
        || (error is OperationCanceledException && !token.IsCancellationRequested);
}
