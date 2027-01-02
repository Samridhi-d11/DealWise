using System.Globalization;
using System.Threading.RateLimiting;
using DealWise.Api.Authentication;
using Microsoft.AspNetCore.RateLimiting;

namespace DealWise.Api.Configuration;

internal static class RequestLimits
{
    private static readonly (string Name, int Count)[] PerMinute =
    [
        ("address-read", 60),
        ("cards-read", 60),
        ("memberships-read", 60),
        ("benefits-read", 60),
        ("search", 15),
        ("savings-read", 60),
        ("products-read", 60),
        ("insights", 5),
        ("saved-read", 60),
        ("saved-write", 60),
        ("lists-read", 60),
        ("lists-plan", 20),
        ("lists-write", 60),
        ("memberships-write", 30),
        ("cards-write", 30),
        ("address-add", 10),
        ("address-edit", 20),
        ("address-remove", 10),
        ("address-default", 20),
        ("profile-write", 20),
        ("postal", 30),
        // Account lockout protects one account. These slow down guessing across many.
        ("sign-in", 30), ("session", 120)
    ];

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
        foreach (var (name, perMinute) in PerMinute) Limit(options, name, perMinute);
    }

    private static void Limit(RateLimiterOptions options, string name, int count) =>
        options.AddPolicy(name, context =>
        {
            // These also work before sign-in, so the network address stands in for the user.
            var key = name is "postal" or "sign-in" or "session" ? context.Connection.RemoteIpAddress?.ToString()
                : context.User.FindFirst(UserClaims.UserId)?.Value;
            return RateLimitPartition.GetFixedWindowLimiter(key ?? "unknown", _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = count, Window = TimeSpan.FromMinutes(1)
            });
        });
}
