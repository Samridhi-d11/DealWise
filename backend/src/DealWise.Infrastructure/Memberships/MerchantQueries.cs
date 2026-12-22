using DealWise.Application.Merchants;
using DealWise.Domain.Memberships;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DealWise.Infrastructure.Memberships;

internal sealed class MerchantQueries(DealWiseDbContext db) : IMerchantQueries
{
    public Task<MerchantOption[]> ListAsync(CancellationToken token) =>
        db.Set<Merchant>().Where(m => m.IsActive).OrderBy(m => m.Name)
            .Select(m => new MerchantOption(m.Code, m.Name)).ToArrayAsync(token);
}
