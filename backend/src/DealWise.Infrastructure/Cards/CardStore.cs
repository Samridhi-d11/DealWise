using DealWise.Application.Cards;
using DealWise.Domain.Cards;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace DealWise.Infrastructure.Cards;

internal sealed class CardStore(DealWiseDbContext db) : ICardStore
{
    private IQueryable<UserCard> Owned(long owner) =>
        db.Set<UserCard>().Where(c => c.UserId == owner && c.IsActive);

    private IQueryable<CardProductNetwork> Pairs => db.Set<CardProductNetwork>();

    public async Task<CardCatalog> ReadAsync(long owner, CancellationToken token)
    {
        var options = await (from p in db.Set<CardProduct>()
                             join b in db.Set<Bank>() on p.BankId equals b.Id
                             where b.IsActive && p.IsActive
                             orderby b.Name, p.Name, p.CardType
                             select new { p.Id, b.Code, Issuer = b.Name, Product = p.Code, p.Name, p.CardType })
            .ToListAsync(token);
        var networks = await (from pair in Pairs
                              join n in db.Set<CardNetwork>() on pair.CardNetworkId equals n.Id
                              where n.IsActive
                              orderby n.Name
                              select new { pair.CardProductId, n.Code }).ToListAsync(token);
        var lookup = networks.ToLookup(x => x.CardProductId, x => x.Code);
        var products = options.Select(p => new ProductOption(p.Code, p.Issuer, p.Product, p.Name,
            p.CardType.ToString(), lookup[p.Id].ToArray())).ToArray();
        var saved = await (from c in Owned(owner)
                           join p in db.Set<CardProduct>() on c.CardProductId equals p.Id
                           join b in db.Set<Bank>() on p.BankId equals b.Id
                           join n in db.Set<CardNetwork>() on c.CardNetworkId equals n.Id into linked
                           from network in linked.DefaultIfEmpty()
                           orderby c.Id descending
                           select new SavedCard(c.PublicId, b.Code, p.Code,
                               network == null ? null : network.Code, c.Nickname)).ToArrayAsync(token);
        return new CardCatalog(products, saved);
    }

    public async Task<CardResult> SaveAsync(long owner, Guid? id, CardInput input, CancellationToken token)
    {
        var row = id.HasValue ? await Owned(owner).SingleOrDefaultAsync(c => c.PublicId == id, token) : null;
        if (id.HasValue && row is null) return CardResult.Missing;
        var product = await (from p in db.Set<CardProduct>()
                             join b in db.Set<Bank>() on p.BankId equals b.Id
                             where b.IsActive && p.IsActive && b.Code == input.IssuerCode && p.Code == input.ProductCode
                             select (long?)p.Id).SingleOrDefaultAsync(token);
        if (product is null) return CardResult.Unsupported;

        long? network = null;
        if (input.NetworkCode is not null)
        {
            network = await (from pair in Pairs
                             join n in db.Set<CardNetwork>() on pair.CardNetworkId equals n.Id
                             where pair.CardProductId == product && n.Code == input.NetworkCode && n.IsActive
                             select (long?)n.Id).SingleOrDefaultAsync(token);
            if (network is null) return CardResult.Unsupported;
        }

        var nickname = string.IsNullOrWhiteSpace(input.Nickname) ? null : input.Nickname.Trim();
        if (row is null) db.Add(new UserCard(owner, product.Value, network, nickname));
        else row.UpdateSelection(product.Value, network, nickname);
        try
        {
            await db.SaveChangesAsync(token);
            return CardResult.Saved;
        }
        catch (DbUpdateException ex) when (ex.GetBaseException() is MySqlException { Number: 1062 })
        {
            return CardResult.Duplicate;
        }
        catch (DbUpdateConcurrencyException)
        {
            return CardResult.Missing;
        }
    }

    public async Task<bool> RemoveAsync(long owner, Guid id, CancellationToken token) =>
        await Owned(owner).Where(c => c.PublicId == id).ExecuteDeleteAsync(token) == 1;
}
