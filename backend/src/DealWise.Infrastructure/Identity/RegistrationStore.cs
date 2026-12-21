using DealWise.Application.Accounts;
using DealWise.Domain.Accounts;
using DealWise.Infrastructure.Persistence;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace DealWise.Infrastructure.Identity;

internal sealed class RegistrationStore(DealWiseDbContext db, UserManager<ApplicationUser> users)
    : IRegistrationStore
{
    public async Task<bool> TryCreateAsync(RegistrationRequest request, CancellationToken cancellationToken)
    {
        var user = new ApplicationUser
        {
            Email = request.Email, UserName = request.Email,
            FullName = request.FullName.Trim(), PhoneNumber = request.Mobile
        };
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        if (!await CreateUserAsync(user, request.Password)) return false;

        db.Add(DefaultAddress(request, user.Id));
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    private async Task<bool> CreateUserAsync(ApplicationUser user, string password)
    {
        IdentityResult result;
        try
        {
            result = await users.CreateAsync(user, password);
        }
        catch (DbUpdateException error) when (error.GetBaseException() is MySqlException { Number: 1062 })
        {
            // A concurrent request can register the same email after the Identity lookup.
            return false;
        }

        if (result.Succeeded) return true;
        if (result.Errors.Any(e => e.Code is "DuplicateEmail" or "DuplicateUserName")) return false;
        throw new ValidationException([new ValidationFailure("Account", "Check your email and password.")]);
    }

    private static UserAddress DefaultAddress(RegistrationRequest request, long userId) => new()
    {
        UserId = userId, IsDefault = true, AddressType = request.AddressType,
        AddressLine1 = request.AddressLine1.Trim(), AddressLine2 = Optional(request.AddressLine2),
        AddressLine3 = Optional(request.AddressLine3), AddressLine4 = Optional(request.AddressLine4),
        City = request.City.Trim(), State = request.State.Trim(), PostalCode = request.PostalCode
    };

    private static string? Optional(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
