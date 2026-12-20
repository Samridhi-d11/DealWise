using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace DealWise.IntegrationTests;

public sealed class RequestDiagnosticsTests
{
    [Theory]
    [InlineData("/api/v1/health", 200)]
    [InlineData("/missing/private-marker", 404)]
    public async Task Request_log_uses_server_id_and_omits_sensitive_inputs(string path, int status)
    {
        var logs = new RequestLogCollector();
        await using var factory = new TestApiFactory();
        using var app = factory.WithWebHostBuilder(host =>
            host.ConfigureLogging(logging => logging.AddProvider(logs)));
        using var client = app.CreateClient();
        client.DefaultRequestHeaders.Add("X-Correlation-ID", "private-marker");

        using var response = await client.GetAsync(path + "?token=private-marker");
        Assert.Equal(status, (int)response.StatusCode);
        var id = Assert.Single(response.Headers.GetValues("X-Correlation-ID"));
        Assert.NotEqual("private-marker", id);
        var entry = await logs.Entry.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(id, entry["TraceId"]);
        Assert.Equal(status, entry["StatusCode"]);
        Assert.True(Assert.IsType<double>(entry["ElapsedMs"]) >= 0);
        Assert.DoesNotContain("private-marker", string.Join(" ", entry.Values));
    }

    private sealed class RequestLogCollector : ILoggerProvider, ILogger
    {
        public TaskCompletionSource<Dictionary<string, object?>> Entry { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        public ILogger CreateLogger(string categoryName) => this;
        public bool IsEnabled(LogLevel level) => true;
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public void Dispose() { }

        public void Log<TState>(LogLevel level, EventId id, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (state is IEnumerable<KeyValuePair<string, object?>> fields &&
                fields.Any(pair => pair.Key == "ElapsedMs"))
            {
                Entry.TrySetResult(fields.ToDictionary());
            }
        }
    }
}
