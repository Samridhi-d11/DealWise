using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace DealWise.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly,
            ServiceLifetime.Transient);
    }
}
