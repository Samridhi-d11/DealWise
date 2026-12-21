using MySql.Data.MySqlClient;

namespace DealWise.IntegrationTests.Accounts;

internal sealed class DisposableMySqlFactAttribute : FactAttribute
{
    public DisposableMySqlFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("DEALWISE_TEST_INSTANCE") is null)
            Skip = "Use scripts/test-mysql.ps1 -Accounts to provision an isolated server.";
    }
}

internal static class DisposableMySql
{
    internal static async Task<string> VerifyAsync()
    {
        var name = Environment.GetEnvironmentVariable("DEALWISE_TEST_INSTANCE")
            ?? throw new InvalidOperationException("Disposable instance required.");
        Assert.Matches("^dwcheck_[a-f0-9]{32}$", name);
        var settings = new MySqlConnectionStringBuilder
        {
            Server = "localhost",
            ConnectionProtocol = MySqlConnectionProtocol.SharedMemory,
            SharedMemoryName = name,
            Database = name,
            UserID = "dw_migration_test",
            Password = Environment.GetEnvironmentVariable("DEALWISE_TEST_PASSWORD"),
            Pooling = false,
            ConnectionTimeout = 5,
            SslMode = MySqlSslMode.Disabled
        };
        await using var connection = new MySqlConnection(settings.ConnectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand(
            "SELECT @@datadir, DATABASE(), CURRENT_USER(), @@skip_networking, @@version", connection);
        await using var reader = await command.ExecuteReaderAsync();
        Assert.True(await reader.ReadAsync());
        var expected = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../../.local", name));
        Assert.Equal(expected, Path.TrimEndingDirectorySeparator(reader.GetString(0)), ignoreCase: true);
        Assert.Equal(name, reader.GetString(1));
        Assert.Equal("dw_migration_test@localhost", reader.GetString(2));
        Assert.Equal(1, reader.GetInt32(3));
        Assert.StartsWith("8.0.", reader.GetString(4));
        return settings.ConnectionString;
    }
}
