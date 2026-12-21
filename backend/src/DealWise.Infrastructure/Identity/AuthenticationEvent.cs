namespace DealWise.Infrastructure.Identity;

internal sealed class AuthenticationEvent
{
    public long Id { get; private set; }
    public long? UserId { get; init; }
    public required short EventType { get; init; }
    public required bool IsSuccessful { get; init; }
    public string? FailureReasonCode { get; init; }
    public required DateTime OccurredAt { get; init; }
    public required string CorrelationId { get; init; }
}
