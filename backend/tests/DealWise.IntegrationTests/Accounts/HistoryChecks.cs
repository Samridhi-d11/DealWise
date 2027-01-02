using System.Net;
using System.Net.Http.Json;
using DealWise.Application.Prices;
using DealWise.Infrastructure.Persistence;
using DealWise.Infrastructure.Search;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MySql.Data.MySqlClient;

namespace DealWise.IntegrationTests.Accounts;

internal static class HistoryChecks
{
    internal static async Task VerifyApiAsync(WebApplicationFactory<Program> app, string jwt)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DealWiseDbContext>();
        var phone = await ProductChecks.PhoneAsync(scope.ServiceProvider);
        var route = $"/api/v1/products/{phone}/history";
        using var client = app.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(route)).StatusCode);
        client.DefaultRequestHeaders.Authorization = new("Bearer", jwt);
        var first = (await client.GetFromJsonAsync<HistoryView>(route))!;
        Assert.Equal((41999m, "NotEnoughHistory"), (first.Current!.Price, first.Advice));

        using var stream = typeof(HistoryChecks).Assembly.GetManifestResourceStream("SampleHistory.sql")!;
        using var reader = new StreamReader(stream);
        var sql = await reader.ReadToEndAsync();
        var batch = sql[sql.IndexOf("START TRANSACTION;", StringComparison.Ordinal)..];
        var settings = new MySqlConnectionStringBuilder(db.Database.GetConnectionString()!)
        {
            AllowUserVariables = true
        };
        await using var connection = new MySqlConnection(settings.ConnectionString);
        await connection.OpenAsync();
        for (var pass = 0; pass < 2; pass++)
        {
            await using var command = new MySqlCommand(batch, connection);
            await command.ExecuteNonQueryAsync();
        }

        var full = (await client.GetFromJsonAsync<HistoryView>(route))!;
        Assert.Equal(first.Days.Length + 69, full.Days.Length);
        Assert.Equal("NearLowest", full.Advice);
        Assert.True(full.Lowest!.Price <= full.Current!.Price && full.Highest!.Price > full.Current.Price);
        Assert.Empty(await new PriceReader(db, [], new SampleHistorySettings(false), TimeProvider.System)
            .ReadAsync(phone, DateTime.UtcNow.AddYears(-1), default));
        var unknown = (await client.GetFromJsonAsync<HistoryView>($"/api/v1/products/{Guid.NewGuid()}/history"))!;
        Assert.Empty(unknown.Days);
        Assert.Null(unknown.Lowest);
    }
}
