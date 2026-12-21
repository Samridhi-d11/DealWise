using DealWise.Application.Abstractions.Persistence;
using DealWise.Infrastructure.Identity;
using DealWise.Infrastructure.Persistence.Configurations;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DealWise.Infrastructure.Persistence;

public sealed class DealWiseDbContext(DbContextOptions<DealWiseDbContext> options)
    : IdentityDbContext<ApplicationUser, ApplicationRole, long>(options), IUnitOfWork
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ConfigureIdentity();
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DealWiseDbContext).Assembly);
        modelBuilder.ApplyAccountConventions();
    }
}
