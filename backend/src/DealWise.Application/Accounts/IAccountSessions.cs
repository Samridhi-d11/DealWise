namespace DealWise.Application.Accounts;

public interface IAccountSessions
{
    Task<UserSession?> LoginAsync(LoginRequest request, string traceId, CancellationToken token);
    Task<UserSession?> RefreshAsync(string secret, CancellationToken token);
    Task LogoutAsync(string secret, string traceId, CancellationToken token);
    Task<AccountProfile?> ProfileAsync(long userId, Guid sessionId, CancellationToken token);
}
