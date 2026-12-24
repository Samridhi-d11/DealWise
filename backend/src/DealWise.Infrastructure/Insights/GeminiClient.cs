using System.Net.Http.Json;
using System.Text.Json;
using DealWise.Infrastructure.Search;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DealWise.Infrastructure.Insights;

// One structured question to Gemini. Failure only means no answer, and nothing from the reply is logged.
public sealed class GeminiClient(
    HttpClient client, IOptionsMonitor<ProviderOptions> options, ILogger<GeminiClient> logger)
{
    public const string Name = "GEMINI";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task<T?> AskAsync<T>(string instructions, string input, object schema, CancellationToken token)
        where T : class
    {
        var settings = options.Get(Name);
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, $"v1beta/models/{settings.Model}:generateContent")
            {
                Content = JsonContent.Create(Body(instructions, input, schema))
            };
            request.Headers.Add("x-goog-api-key", settings.ApiKey);
            using var response = await client.SendAsync(request, token);
            response.EnsureSuccessStatusCode();
            await using var body = await response.Content.ReadAsStreamAsync(token);
            using var document = await JsonDocument.ParseAsync(body, default, token);
            return Answer(document.RootElement) is { } answer ? JsonSerializer.Deserialize<T>(answer, Json) : null;
        }
        catch (OperationCanceledException error) when (!token.IsCancellationRequested) { return Failed<T>(error); }
        catch (Exception error) when (error is HttpRequestException or JsonException) { return Failed<T>(error); }
    }

    private static object Body(string instructions, string input, object schema) => new
    {
        systemInstruction = new { parts = new[] { new { text = instructions } } },
        contents = new[] { new { role = "user", parts = new[] { new { text = input } } } },
        generationConfig = new
        {
            temperature = 0, responseFormat = new { text = new { mimeType = "APPLICATION_JSON", schema } }
        }
    };

    private static string? Answer(JsonElement root) =>
        First(root, "candidates") is { } candidate && candidate.TryGetProperty("content", out var content)
        && First(content, "parts") is { } part && part.TryGetProperty("text", out var text)
        && text.ValueKind == JsonValueKind.String ? text.GetString() : null;

    private static JsonElement? First(JsonElement parent, string name) =>
        parent.ValueKind == JsonValueKind.Object && parent.TryGetProperty(name, out var items)
        && items.ValueKind == JsonValueKind.Array && items.GetArrayLength() > 0
        && items[0].ValueKind == JsonValueKind.Object ? items[0] : null;

    private T? Failed<T>(Exception error) where T : class
    {
        logger.LogWarning("AI request failed: {Provider} {Reason}", Name, error.GetType().Name);
        return null;
    }
}
