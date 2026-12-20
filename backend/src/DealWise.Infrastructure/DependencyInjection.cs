using DealWise.Application.Abstractions.Persistence;
using DealWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DealWise.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        return services;
    }

    // Opt in only when a database provider and its configuration have been approved.
    public static IServiceCollection AddPersistence(
        this IServiceCollection services, Action<DbContextOptionsBuilder> configureProvider)
    {
        services.AddScoped<AuditSaveChangesInterceptor>();
        services.AddDbContext<DealWiseDbContext>((provider, options) =>
        {
            configureProvider(options);
            options.AddInterceptors(provider.GetRequiredService<AuditSaveChangesInterceptor>());
        });
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<DealWiseDbContext>());
        return services;
    }
}
