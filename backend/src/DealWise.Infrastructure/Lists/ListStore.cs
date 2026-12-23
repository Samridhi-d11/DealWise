using DealWise.Application.Lists;
using DealWise.Domain.Lists;
using DealWise.Domain.Products;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace DealWise.Infrastructure.Lists;

internal sealed class ListStore(DealWiseDbContext db) : IListStore
{
    private IQueryable<ShoppingList> Owned(long owner) => db.Set<ShoppingList>().Where(l => l.UserId == owner);

    private IQueryable<ShoppingListItem> Items(long owner, Guid list, Guid variant) =>
        from i in db.Set<ShoppingListItem>()
        join l in Owned(owner) on i.ShoppingListId equals l.Id
        join v in db.Set<ProductVariant>() on i.ProductVariantId equals v.Id
        where l.PublicId == list && v.PublicId == variant
        select i;

    public Task<ListSummary[]> ListAsync(long owner, CancellationToken token) =>
        Owned(owner).OrderByDescending(l => l.Id).Select(l => new ListSummary(l.PublicId, l.Name, l.BudgetAmount,
            db.Set<ShoppingListItem>().Count(i => i.ShoppingListId == l.Id))).ToArrayAsync(token);

    public async Task<ListDetails?> ReadAsync(long owner, Guid list, CancellationToken token)
    {
        var row = await Owned(owner).AsNoTracking().SingleOrDefaultAsync(l => l.PublicId == list, token);
        if (row is null) return null;
        var items = await (from i in db.Set<ShoppingListItem>()
                           join v in db.Set<ProductVariant>() on i.ProductVariantId equals v.Id
                           join p in db.Set<Product>() on v.ProductId equals p.Id
                           where i.ShoppingListId == row.Id
                           orderby i.Id
                           select new ListItem(v.PublicId, p.Name, v.Label, i.Quantity)).ToArrayAsync(token);
        return new ListDetails(row.PublicId, row.Name, row.BudgetAmount, items);
    }

    public async Task<Guid?> CreateAsync(long owner, ListInput input, CancellationToken token)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(token);
        // Lock the account so two requests cannot both take the last place.
        await db.Users.FromSql($"SELECT * FROM users WHERE id = {owner} FOR UPDATE").AsNoTracking().ToListAsync(token);
        if (await Owned(owner).CountAsync(token) >= ShoppingList.MaximumPerUser) return null;
        var list = new ShoppingList(owner, input.Name.Trim(), input.Budget);
        db.Add(list);
        await db.SaveChangesAsync(token);
        await transaction.CommitAsync(token);
        return list.PublicId;
    }

    public async Task<ListResult> UpdateAsync(long owner, Guid list, ListInput input, CancellationToken token)
    {
        var row = await Owned(owner).SingleOrDefaultAsync(l => l.PublicId == list, token);
        if (row is null) return ListResult.Missing;
        row.Update(input.Name.Trim(), input.Budget);
        return await SaveAsync(token);
    }

    public async Task<bool> DeleteAsync(long owner, Guid list, CancellationToken token) =>
        await Owned(owner).Where(l => l.PublicId == list).ExecuteDeleteAsync(token) == 1;

    public async Task<ListResult> AddItemAsync(long owner, Guid list, ItemInput input, CancellationToken token)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(token);
        // Lock the list so two requests cannot both take the last place.
        var key = list.ToByteArray(true);
        var row = await db.Set<ShoppingList>()
            .FromSql($"SELECT * FROM shopping_lists WHERE public_id = {key} AND user_id = {owner} FOR UPDATE")
            .AsNoTracking().SingleOrDefaultAsync(token);
        if (row is null) return ListResult.Missing;
        var variant = await db.Set<ProductVariant>().Where(v => v.PublicId == input.VariantId)
            .Select(v => (long?)v.Id).SingleOrDefaultAsync(token);
        if (variant is null) return ListResult.UnknownProduct;
        var saved = await db.Set<ShoppingListItem>().Where(i => i.ShoppingListId == row.Id)
            .Select(i => i.ProductVariantId).ToListAsync(token);
        if (saved.Contains(variant.Value)) return ListResult.Duplicate;
        if (saved.Count >= ShoppingList.MaximumItems) return ListResult.Full;
        db.Add(new ShoppingListItem(row.Id, variant.Value, input.Quantity));
        var result = await SaveAsync(token);
        await transaction.CommitAsync(token);
        return result;
    }

    public async Task<ListResult> ChangeItemAsync(long owner, Guid list, Guid variant, int quantity, CancellationToken token)
    {
        var item = await Items(owner, list, variant).SingleOrDefaultAsync(token);
        if (item is null) return ListResult.Missing;
        item.ChangeQuantity(quantity);
        return await SaveAsync(token);
    }

    public async Task<bool> RemoveItemAsync(long owner, Guid list, Guid variant, CancellationToken token)
    {
        var id = await Items(owner, list, variant).Select(i => (long?)i.Id).SingleOrDefaultAsync(token);
        return id is not null && await db.Set<ShoppingListItem>().Where(i => i.Id == id).ExecuteDeleteAsync(token) == 1;
    }

    private async Task<ListResult> SaveAsync(CancellationToken token)
    {
        try
        {
            await db.SaveChangesAsync(token);
            return ListResult.Saved;
        }
        catch (DbUpdateConcurrencyException)
        {
            return ListResult.Missing;
        }
        catch (DbUpdateException error) when (error.GetBaseException() is MySqlException { Number: 1452 })
        {
            return ListResult.Missing;
        }
    }
}
