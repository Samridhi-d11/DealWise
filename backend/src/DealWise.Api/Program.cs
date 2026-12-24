using DealWise.Api.Authentication;
using DealWise.Api.Configuration;
using DealWise.Api.Errors;
using DealWise.Application;
using DealWise.Infrastructure;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;
    options.ValidateOnBuild = true;
});

builder.WebHost.ConfigureKestrel(server =>
{
    server.AddServerHeader = false;
    server.Limits.MaxRequestBodySize = SecurityHeaders.MaximumBody;
});

builder.Services.AddApplication().AddInfrastructure();
AccessTokens.Configure(builder);
builder.Services.AddControllers();
builder.Services.AddPostalLookup();
builder.AddProductSearch();
builder.Services.AddRateLimiter(RequestLimits.Configure);
builder.Services.AddProblemDetails(options =>
    options.CustomizeProblemDetails = details =>
        details.ProblemDetails.Extensions["traceId"] = details.HttpContext.TraceIdentifier);
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddOptions<ApiOptions>()
    .BindConfiguration("Api", binder => binder.ErrorOnUnknownConfiguration = true)
    .Validate(options => !string.IsNullOrWhiteSpace(options.Title), "Api:Title is required.")
    .ValidateOnStart();

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDevelopmentDatabase(builder.Configuration);
    builder.Services.AddSwaggerGen();
    builder.Services.AddOptions<SwaggerGenOptions>().Configure<IOptions<ApiOptions>>(
        (swagger, api) => swagger.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = api.Value.Title,
            Version = "v1"
        }));
}

var app = builder.Build();
if (app.Environment.IsDevelopment() && args.Contains("--check-database"))
{
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.CheckDevelopmentDatabaseAsync();
    return;
}

app.UseMiddleware<RequestDiagnosticsMiddleware>();
app.UseSecurityHeaders();
app.UseExceptionHandler();
app.UseStatusCodePages();
if (app.Environment.IsDevelopment() &&
    app.Services.GetRequiredService<IOptions<ApiOptions>>().Value.SwaggerEnabled)
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers();
app.Run();

public partial class Program;
