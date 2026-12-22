using Microsoft.Extensions.DependencyInjection.Extensions;
using DealWise.Application.Addresses;
using DealWise.Application.Alternatives;
using DealWise.Application.Benefits;
using DealWise.Application.Cards;
using DealWise.Application.Lists;
using DealWise.Application.Memberships;
using DealWise.Application.Merchants;
using DealWise.Application.Prices;
using DealWise.Application.Saved;
using DealWise.Application.Savings;
using DealWise.Application.Search;
using DealWise.Infrastructure.Lists;
using DealWise.Infrastructure.Saved;
using DealWise.Infrastructure.Savings;
using DealWise.Infrastructure.Search;
using DealWise.Infrastructure.Benefits;
using DealWise.Infrastructure.Memberships;
using DealWise.Infrastructure.Cards;
using DealWise.Infrastructure.Addresses;
using DealWise.Application.Accounts;
using DealWise.Application.Abstractions.Persistence;
using DealWise.Infrastructure.Persistence;
using DealWise.Infrastructure.Identity;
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

    // Opt in explicitly. The health-only host does not open a database connection.
    public static IServiceCollection AddPersistence(
        this IServiceCollection services, Action<DbContextOptionsBuilder> configureProvider)
    {
        services.AddScoped<IAddressStore, AddressStore>();
        services.AddScoped<ICardStore, CardStore>();
        services.AddScoped<IMembershipStore, MembershipStore>();
        services.AddScoped<IMerchantQueries, MerchantQueries>();
        services.AddMemoryCache();
        services.AddScoped<IProductCatalog, ProductCatalog>();
        services.AddScoped<SearchProducts>();
        services.AddScoped<CachedSearch>();
        services.AddScoped<ISavingsReader, SavingsReader>();
        services.AddScoped<CompareSavings>();
        services.AddScoped<IAlternativeReader, AlternativeReader>();
        services.AddScoped<FindAlternatives>();
        services.TryAddSingleton(new SampleHistorySettings(false));
        services.AddScoped<IPriceReader, PriceReader>();
        services.AddScoped<ReadPriceHistory>();
        services.AddScoped<IWishlistStore, WishlistStore>();
        services.AddScoped<IHistoryStore, HistoryStore>();
        services.AddScoped<ReadWishlist>();
        services.AddScoped<IListStore, ListStore>();
        services.AddScoped<PlanBasket>();
        services.AddScoped<IWalletReader, WalletReader>();
        services.AddScoped<EstimateBenefits>();
        services.AddScoped<IAddressQueries, AddressQueries>();
        services.AddScoped<CreateAddress>();
        services.AddScoped<UpdateAddress>();
        services.AddScoped<DeleteAddress>();
        services.AddScoped<SetDefaultAddress>();
        services.AddScoped<IProfileStore, ProfileStore>();
        services.AddScoped<IAccountSessions, AccountSessions>();
        services.AddScoped<IRegistrationStore, RegistrationStore>();
        services.AddScoped<AuditSaveChangesInterceptor>();
        services.AddDbContext<DealWiseDbContext>((provider, options) =>
        {
            configureProvider(options);
            options.AddInterceptors(provider.GetRequiredService<AuditSaveChangesInterceptor>());
        });
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<DealWiseDbContext>());
        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            options.Password.RequiredLength = 8;
            options.User.RequireUniqueEmail = true;
            options.SignIn.RequireConfirmedEmail = false;
        }).AddUserStore<AccountStore>();
        return services;
    }
}
