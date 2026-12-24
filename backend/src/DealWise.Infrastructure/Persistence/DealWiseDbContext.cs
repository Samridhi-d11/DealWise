using DealWise.Application.Abstractions.Persistence;
using DealWise.Infrastructure.Identity;
using DealWise.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace DealWise.Infrastructure.Persistence;

public sealed class DealWiseDbContext(DbContextOptions<DealWiseDbContext> options)
    : DbContext(options), IUnitOfWork
{
    public DbSet<ApplicationUser> Users => Set<ApplicationUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ConfigureIdentity();
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DealWiseDbContext).Assembly);
        modelBuilder.ApplyAccountConventions();
    }
}
