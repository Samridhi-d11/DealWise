namespace DealWise.Application.Accounts;

public interface IProfileStore
{
    Task<AccountProfile?> UpdateAsync(long userId, UpdateProfileRequest request, CancellationToken token);
    Task<PasswordChangeResult> ChangePasswordAsync(
        long userId, ChangePasswordRequest request, string traceId, CancellationToken token);
}
