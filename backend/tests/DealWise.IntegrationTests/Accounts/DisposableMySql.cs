using System.Globalization;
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
            Database = name,
            UserID = "dw_migration_test",
            Password = Environment.GetEnvironmentVariable("DEALWISE_TEST_PASSWORD"),
            Pooling = false,
            ConnectionTimeout = 5,
            SslMode = MySqlSslMode.Disabled
        };
        UseLocalTransport(settings, name);
        await using var connection = new MySqlConnection(settings.ConnectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand(
            "SELECT @@datadir, DATABASE(), CURRENT_USER(), @@skip_networking, @@version, @@bind_address", connection);
        await using var reader = await command.ExecuteReaderAsync();
        Assert.True(await reader.ReadAsync());
        var expected = InstanceDirectory(name);
        Assert.Equal(expected, Path.TrimEndingDirectorySeparator(reader.GetString(0)), ignoreCase: true);
        Assert.Equal(name, reader.GetString(1));
        Assert.Equal("dw_migration_test@localhost", reader.GetString(2));
        if (OperatingSystem.IsWindows()) Assert.Equal(1, reader.GetInt32(3));
        else Assert.Equal("127.0.0.1", reader.GetString(5));
        Assert.StartsWith("8.0.", reader.GetString(4));
        return settings.ConnectionString;
    }
    // Windows uses shared memory. The connector cannot open Unix sockets asynchronously,
    // so other platforms use a random loopback port.
    private static void UseLocalTransport(MySqlConnectionStringBuilder settings, string name)
    {
        if (OperatingSystem.IsWindows())
        {
            settings.Server = "localhost";
            settings.ConnectionProtocol = MySqlConnectionProtocol.SharedMemory;
            settings.SharedMemoryName = name;
            return;
        }

        settings.Server = "127.0.0.1";
        settings.Port = uint.Parse(Environment.GetEnvironmentVariable("DEALWISE_TEST_PORT")
            ?? throw new InvalidOperationException("Disposable port required."), CultureInfo.InvariantCulture);
        settings.AllowPublicKeyRetrieval = true;
    }

    private static string InstanceDirectory(string name) =>
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../../.local", name));
}
