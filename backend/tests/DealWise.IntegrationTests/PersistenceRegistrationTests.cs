using DealWise.Application.Abstractions.Persistence;
using DealWise.Infrastructure;
using DealWise.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace DealWise.IntegrationTests;

public sealed class PersistenceRegistrationTests
{
    [Fact]
    public void Unit_of_work_reuses_context_only_within_its_scope()
    {
        var services = new ServiceCollection();
        services.AddInfrastructure().AddPersistence(_ => { });
        using var provider = services.BuildServiceProvider(validateScopes: true);
        using var first = provider.CreateScope();
        using var second = provider.CreateScope();

        var context = first.ServiceProvider.GetRequiredService<DealWiseDbContext>();
        Assert.Same(context, first.ServiceProvider.GetRequiredService<IUnitOfWork>());
        Assert.NotSame(context, second.ServiceProvider.GetRequiredService<IUnitOfWork>());
        Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<IUnitOfWork>());
    }
}
