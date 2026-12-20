using DealWise.Application.Abstractions.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DealWise.Infrastructure.Persistence;

public sealed class DealWiseDbContext(DbContextOptions<DealWiseDbContext> options)
    : DbContext(options), IUnitOfWork
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DealWiseDbContext).Assembly);
    }
}
