namespace DealWise.Application.Memberships;

public interface IMembershipStore
{
    Task<MembershipOption[]> ListAsync(long owner, CancellationToken token);
    Task<MembershipResult> SaveAsync(long owner, AddMembership selection, bool editing, CancellationToken token);
    Task<bool> RemoveAsync(long owner, string merchant, string plan, CancellationToken token);
}
