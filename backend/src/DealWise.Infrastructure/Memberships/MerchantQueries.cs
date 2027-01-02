using DealWise.Application.Merchants;
using DealWise.Domain.Memberships;
using DealWise.Domain.Products;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DealWise.Infrastructure.Memberships;

internal sealed class MerchantQueries(DealWiseDbContext db) : IMerchantQueries
{
    // Hundreds of stores are saved only for their gift cards, so list just those DealWise compares or has plans for.
    public Task<MerchantOption[]> ListAsync(CancellationToken token) =>
        db.Set<Merchant>()
            .Where(m => m.IsActive && (db.Set<MerchantDomain>().Any(d => d.MerchantId == m.Id)
                || db.Set<MembershipPlan>().Any(p => p.MerchantId == m.Id)))
            .OrderBy(m => m.Name)
            .Select(m => new MerchantOption(m.Code, m.Name)).ToArrayAsync(token);
}
