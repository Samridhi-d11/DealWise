using DealWise.Infrastructure;
using DealWise.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace DealWise.IntegrationTests;

public sealed class PersistenceRegistrationTests
{
    [Fact]
    public void A_context_is_shared_only_within_its_scope()
    {
        var services = new ServiceCollection();
        services.AddInfrastructure().AddPersistence(_ => { });
        using var provider = services.BuildServiceProvider(validateScopes: true);
        using var first = provider.CreateScope();
        using var second = provider.CreateScope();

        var context = first.ServiceProvider.GetRequiredService<DealWiseDbContext>();
        Assert.Same(context, first.ServiceProvider.GetRequiredService<DealWiseDbContext>());
        Assert.NotSame(context, second.ServiceProvider.GetRequiredService<DealWiseDbContext>());
        Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<DealWiseDbContext>());
    }
}
