using System.Net;
using System.Net.Http.Json;
using DealWise.Application.Accounts;
using DealWise.Application.Saved;
using DealWise.Application.Insights;
using DealWise.Application.Search;
using DealWise.Domain.Accounts;
using DealWise.Infrastructure;
using DealWise.Infrastructure.Persistence;
using DealWise.Infrastructure.Insights;
using DealWise.Infrastructure.Search;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DealWise.IntegrationTests.Accounts;

internal static class RegistrationChecks
{
    private const string Route = "/api/v1/auth/register";

    internal static async Task VerifyAsync(string connection)
    {
        await using var factory = new TestApiFactory();
        await using var app = factory.WithWebHostBuilder(host => host.ConfigureServices(services =>
        {
            services.AddPersistence(options => options.UseMySQL(connection));
            services.AddSingleton<IProductSource, SampleSource>();
            services.AddSingleton<IInsightSource, SampleInsights>();
        }));
        using var client = app.CreateClient();
        client.DefaultRequestHeaders.Add("X-DealWise", "1");
        var request = Sample("signup@example.invalid", "560001");
        using var created = await client.PostAsJsonAsync(Route, request);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        using var duplicate = await client.PostAsJsonAsync(Route, Sample("SIGNUP@example.invalid", "560001"));
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        var invalid = Sample("rollback@example.invalid", "012345");
        using var rejected = await client.PostAsJsonAsync(Route, invalid);
        Assert.Equal(HttpStatusCode.BadRequest, rejected.StatusCode);

        await using (var failing = app.Services.CreateAsyncScope())
        {
            var store = failing.ServiceProvider.GetRequiredService<IRegistrationStore>();
            await Assert.ThrowsAsync<DbUpdateException>(() => store.TryCreateAsync(invalid, default));
        }
        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DealWiseDbContext>();
        var user = await db.Users.SingleAsync();
        Assert.Equal(request.Email, user.Email);
        Assert.False(user.EmailConfirmed);
        Assert.Equal(request.Mobile, user.PhoneNumber);
        Assert.False(string.IsNullOrWhiteSpace(user.PasswordHash));
        Assert.NotEqual(request.Password, user.PasswordHash);
        var address = await db.Set<UserAddress>().SingleAsync();
        Assert.Equal(user.Id, address.UserId);
        Assert.True(address.IsDefault);
        Assert.Equal(request.AddressType, address.AddressType);
        Assert.Equal(request.PostalCode, address.PostalCode);
        Assert.Null(address.AddressLine2);
        await SavedChecks.VerifyLimitAsync(scope.ServiceProvider.GetRequiredService<IHistoryStore>(), user.Id);
        await SessionChecks.VerifyAsync(app, request);
        await ProfileChecks.VerifyAsync(app);
    }

    internal static RegistrationRequest Sample(string email, string pin) => new()
    {
        FullName = "Sample Shopper", Email = email, Mobile = "9000000000",
        Password = Guid.NewGuid().ToString("N") + "Aa1!",
        AddressLine1 = "Fixture", City = "Test City", State = "Kerala",
        AddressType = AddressType.Home, PostalCode = pin
    };
}
