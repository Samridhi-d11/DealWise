using DealWise.Application.Benefits;
using DealWise.Domain.Benefits;
using DealWise.Domain.Cards;
using DealWise.Domain.Memberships;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DealWise.Infrastructure.Benefits;

internal sealed class WalletReader(DealWiseDbContext db, TimeProvider clock) : IWalletReader
{
    public Task<long?> FindMerchantAsync(string code, CancellationToken token) =>
        db.Set<Merchant>().Where(m => m.Code == code && m.IsActive)
            .Select(m => (long?)m.Id).SingleOrDefaultAsync(token);

    public async Task<Wallet> ReadAsync(long owner, CancellationToken token)
    {
        var plans = await (from p in db.Set<MembershipPlan>()
                           join m in db.Set<Merchant>() on p.MerchantId equals m.Id
                           where p.IsActive && m.IsActive
                           select new WalletPlan(p.Id, m.Id, m.Name + " " + p.Name))
            .ToDictionaryAsync(p => p.Id, token);
        var today = UserMembership.IndiaDate(clock.GetUtcNow());
        var saved = await db.Set<UserMembership>().AsNoTracking().Where(m => m.UserId == owner).ToListAsync(token);
        var active = saved.Where(m => plans.ContainsKey(m.MembershipPlanId) && m.IsActiveOn(today))
            .Select(m => m.MembershipPlanId).ToHashSet();
        var programs = await db.Set<RewardProgram>().AsNoTracking().ToDictionaryAsync(p => p.Id, token);
        return new Wallet(await CardsAsync(owner, token), active, programs, plans);
    }

    private async Task<WalletCard[]> CardsAsync(long owner, CancellationToken token)
    {
        var rows = await (from c in db.Set<UserCard>()
                          join p in db.Set<CardProduct>() on c.CardProductId equals p.Id
                          join b in db.Set<Bank>() on p.BankId equals b.Id
                          where c.UserId == owner && c.IsActive && p.IsActive && b.IsActive
                          orderby c.Id
                          select new { c.PublicId, c.Nickname, p.BankId, p.Id, p.Name, p.CardType, Issuer = b.Name })
            .ToListAsync(token);
        var products = rows.Select(r => r.Id).ToArray();
        var benefits = await db.Set<CardBenefit>().AsNoTracking()
            .Where(b => products.Contains(b.CardProductId)).ToListAsync(token);
        var lookup = benefits.ToLookup(b => b.CardProductId);
        return rows.Select(r => new WalletCard(r.PublicId, r.BankId, r.Id, r.Issuer, r.Name, r.CardType, r.Nickname,
            lookup[r.Id].ToArray())).ToArray();
    }
}
