using DealWise.Application.Memberships;
using DealWise.Domain.Memberships;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DealWise.Infrastructure.Memberships;

internal sealed class MembershipStore(DealWiseDbContext db, TimeProvider clock) : IMembershipStore
{
    // MySQL stores dates from the year 1000 onwards.
    private const int FirstStoredYear = 1000;

    private IQueryable<UserMembership> Owned(long owner) =>
        db.Set<UserMembership>().Where(m => m.UserId == owner);

    private IQueryable<MembershipPlan> Find(string merchant, string plan, bool activeOnly) =>
        from p in db.Set<MembershipPlan>()
        join m in db.Set<Merchant>() on p.MerchantId equals m.Id
        where m.Code == merchant && p.Code == plan && (!activeOnly || (p.IsActive && m.IsActive))
        select p;

    public async Task<MembershipOption[]> ListAsync(long owner, CancellationToken token)
    {
        var today = UserMembership.IndiaDate(clock.GetUtcNow());
        var rows = await (from p in db.Set<MembershipPlan>().AsNoTracking()
                          join m in db.Set<Merchant>() on p.MerchantId equals m.Id
                          join s in Owned(owner) on p.Id equals s.MembershipPlanId into saved
                          from entry in saved.DefaultIfEmpty()
                          where (p.IsActive && m.IsActive) || entry != null
                          orderby m.Name, p.Name
                          select new { Merchant = m, Plan = p, Entry = entry, Available = p.IsActive && m.IsActive })
            .ToListAsync(token);
        return rows.Select(x => new MembershipOption(x.Merchant.Code, x.Merchant.Name,
            x.Plan.Code, x.Plan.Name, x.Available, x.Entry != null, x.Entry?.ExpiresOn,
            x.Available && x.Entry?.IsActiveOn(today) == true)).ToArray();
    }

    public async Task<MembershipResult> SaveAsync(long owner, AddMembership selection,
        bool editing, CancellationToken token)
    {
        if (selection.ExpiresOn is { Year: < FirstStoredYear }) return MembershipResult.Invalid;
        var id = await Find(selection.MerchantCode, selection.PlanCode, true)
            .Select(p => (long?)p.Id).SingleOrDefaultAsync(token);
        if (!id.HasValue) return MembershipResult.Invalid;

        if (editing)
        {
            var saved = await Owned(owner).SingleOrDefaultAsync(m => m.MembershipPlanId == id, token);
            if (saved is null) return MembershipResult.Missing;
            saved.UpdateExpiry(selection.ExpiresOn);
        }
        else db.Add(new UserMembership(owner, id.Value, selection.ExpiresOn));

        try
        {
            await db.SaveChangesAsync(token);
            return MembershipResult.Saved;
        }
        catch (DbUpdateException error) when (error.IsDuplicateKey())
        {
            return MembershipResult.Duplicate;
        }
        catch (DbUpdateConcurrencyException)
        {
            return MembershipResult.Missing;
        }
    }

    public async Task<bool> RemoveAsync(long owner, string merchant, string plan, CancellationToken token)
    {
        var id = await Find(merchant, plan, false).Select(p => (long?)p.Id).SingleOrDefaultAsync(token);
        return id.HasValue && await Owned(owner).Where(m => m.MembershipPlanId == id)
            .ExecuteDeleteAsync(token) == 1;
    }
}
