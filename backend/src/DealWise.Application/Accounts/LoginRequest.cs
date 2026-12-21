namespace DealWise.Application.Accounts;

public sealed class LoginRequest
{
    public required string Email { get; init; }
    public required string Password { get; init; }
    public bool RememberMe { get; init; }
}
