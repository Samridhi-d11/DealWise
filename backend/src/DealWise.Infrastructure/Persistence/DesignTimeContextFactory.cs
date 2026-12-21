using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DealWise.Infrastructure.Persistence;

// Scaffolding requires a dialect only. Never load a runtime connection or user secrets here.
internal sealed class DesignTimeContextFactory : IDesignTimeDbContextFactory<DealWiseDbContext>
{
    public DealWiseDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<DealWiseDbContext>()
            .UseMySQL("Server=design-only.invalid;Database=design_only;Pooling=false")
            .Options;
        return new DealWiseDbContext(options);
    }
}
