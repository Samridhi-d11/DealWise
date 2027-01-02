using DealWise.Application.Savings;
using DealWise.Application.Search;
using DealWise.Domain.Cards;
using DealWise.Domain.Memberships;
using DealWise.Domain.Savings;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DealWise.Infrastructure.Savings;

internal sealed class GiftCardQueries(
    DealWiseDbContext db, TimeProvider clock, IEnumerable<IProductSource> sources) : IGiftCardQueries
{
    private readonly bool _sample = sources.Any(s => s.IsSample);

    public Task<GiftCardOption[]> ListAsync(CancellationToken token)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        return (from v in db.Set<VoucherOffer>()
                join m in db.Set<Merchant>() on v.MerchantId equals m.Id
                where m.IsActive && v.ValidFrom <= now && (v.ValidUntil == null || v.ValidUntil > now)
                    && (_sample || !v.Code.StartsWith(SavingsReader.SamplePrefix))
                orderby m.Name, v.DiscountPercent descending, v.Seller
                select new GiftCardOption(m.Name, v.Seller, v.DiscountPercent, v.Denomination, v.MaximumFaceValue,
                    v.VerifiedAt == null ? null : DateTime.SpecifyKind(v.VerifiedAt.Value, DateTimeKind.Utc),
                    v.SourceUrl,
                    db.Set<Bank>().Where(b => b.Id == v.BankId).Select(b => b.Name).SingleOrDefault(),
                    v.MonthlyLimit))
            .ToArrayAsync(token);
    }
}
