namespace DealWise.Infrastructure.Identity;

internal sealed class AuthenticationEvent
{
    // Saved as numbers, so existing values must keep their meaning.
    internal const short Login = 1, Logout = 2, PasswordChange = 3;

    public long Id { get; private set; }
    public long? UserId { get; init; }
    public required short EventType { get; init; }
    public required bool IsSuccessful { get; init; }
    public string? FailureReasonCode { get; init; }
    public required DateTime OccurredAt { get; init; }
    public required string CorrelationId { get; init; }
}
