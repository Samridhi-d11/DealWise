namespace DealWise.Api.Configuration;

public sealed class ApiOptions
{
    public string Title { get; init; } = string.Empty;
    public bool SwaggerEnabled { get; init; }
}
