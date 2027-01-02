namespace DealWise.Application.Search;

// The message is safe to log. Provider responses and request addresses are never included.
public sealed class SourceUnavailableException(string message) : Exception(message);
