using DealWise.Application.Addresses;
using DealWise.Domain.Accounts;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DealWise.Infrastructure.Addresses;

internal sealed class AddressQueries(DealWiseDbContext db) : IAddressQueries
{
    public Task<AddressResponse[]> ListAsync(long owner, CancellationToken token) =>
        db.Set<UserAddress>().AsNoTracking().Where(a => a.UserId == owner)
            .OrderByDescending(a => a.IsDefault).ThenByDescending(a => a.CreatedAt).ThenByDescending(a => a.Id)
            .Select(a => new AddressResponse(a.PublicId, a.IsDefault, a.AddressType, a.AddressLine1,
                a.City, a.State, a.PostalCode, a.AddressLine2, a.AddressLine3, a.AddressLine4,
                a.District, a.CustomLabel))
            .ToArrayAsync(token);
}
