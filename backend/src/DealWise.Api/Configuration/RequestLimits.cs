using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace DealWise.Api.Configuration;

internal static class RequestLimits
{
    internal static void Configure(RateLimiterOptions options)
    {
        options.RejectionStatusCode = 429;
        options.OnRejected = async (context, token) =>
        {
            if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retry))
                context.HttpContext.Response.Headers.RetryAfter =
                    Math.Ceiling(retry.TotalSeconds).ToString(CultureInfo.InvariantCulture);
            await Results.Problem(statusCode: 429, title: "Too many requests. Try again shortly.")
                .ExecuteAsync(context.HttpContext);
        };
        Limit(options, "address-read", 60);
        Limit(options, "cards-read", 60);
        Limit(options, "memberships-read", 60);
        Limit(options, "benefits-read", 60);
        Limit(options, "search", 15);
        Limit(options, "savings-read", 60);
        Limit(options, "products-read", 60);
        Limit(options, "saved-read", 60);
        Limit(options, "saved-write", 60);
        Limit(options, "lists-read", 60);
        Limit(options, "lists-plan", 20);
        Limit(options, "lists-write", 60);
        Limit(options, "memberships-write", 30);
        Limit(options, "cards-write", 30);
        Limit(options, "address-add", 10);
        Limit(options, "address-edit", 20);
        Limit(options, "address-remove", 10);
        Limit(options, "address-default", 20);
        Limit(options, "profile-write", 20);
        Limit(options, "postal", 30);
        // Account lockout protects one account. These slow down guessing across many.
        Limit(options, "sign-in", 30);
        Limit(options, "session", 120);
    }

    private static void Limit(RateLimiterOptions options, string name, int count) =>
        options.AddPolicy(name, context =>
        {
            var key = name is "postal" or "sign-in" or "session" ? context.Connection.RemoteIpAddress?.ToString()
                : context.User.FindFirst("sub")?.Value;
            return RateLimitPartition.GetFixedWindowLimiter(key ?? "unknown", _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = count, Window = TimeSpan.FromMinutes(1)
            });
        });
}
