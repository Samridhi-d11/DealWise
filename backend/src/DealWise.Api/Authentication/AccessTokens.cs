using System.Globalization;
using System.Security.Claims;
using System.Security.Cryptography;
using DealWise.Application.Accounts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace DealWise.Api.Authentication;

internal sealed class AccessTokens(SymmetricSecurityKey key, TimeProvider clock)
{
    private const string Issuer = "DealWise.Api";
    private const string Audience = "DealWise.Web";
    private const int LifetimeMinutes = 15, MinimumKeyBytes = 32;

    public string Create(UserSession session)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var expires = now.AddMinutes(LifetimeMinutes);
        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = Issuer, Audience = Audience, IssuedAt = now, NotBefore = now,
            Expires = session.ExpiresAt < expires ? session.ExpiresAt : expires,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
            Subject = new ClaimsIdentity([
                new Claim(UserClaims.UserId, session.UserId.ToString(CultureInfo.InvariantCulture)),
                new Claim(UserClaims.SessionId, session.SessionId.ToString())
            ])
        });
    }

    internal static void Configure(WebApplicationBuilder builder)
    {
        var configured = builder.Configuration["Jwt:SigningKey"];
        if (configured is null && builder.Configuration["Database:Password"] is not null)
            throw new InvalidOperationException("Set Jwt:SigningKey in API User Secrets.");
        // Unconfigured health-only hosts and isolated tests use a process-local key.
        var bytes = configured is null
            ? RandomNumberGenerator.GetBytes(MinimumKeyBytes) : Convert.FromBase64String(configured);
        if (bytes.Length < MinimumKeyBytes) throw new InvalidOperationException("Invalid Jwt:SigningKey.");
        var signingKey = new SymmetricSecurityKey(bytes);
        builder.Services.AddSingleton(signingKey);
        builder.Services.AddSingleton<AccessTokens>();
        builder.Services.AddAuthorization();
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.IncludeErrorDetails = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true, ValidIssuer = Issuer,
                ValidateAudience = true, ValidAudience = Audience,
                ValidateIssuerSigningKey = true, IssuerSigningKey = signingKey,
                ValidateLifetime = true, ClockSkew = TimeSpan.Zero,
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256]
            };
            options.Events = new JwtBearerEvents { OnTokenValidated = ValidateSessionAsync };
        });
    }

    private static async Task ValidateSessionAsync(TokenValidatedContext context)
    {
        var sessions = context.HttpContext.RequestServices.GetService<IAccountSessions>();
        if (sessions is not null && long.TryParse(context.Principal?.FindFirstValue(UserClaims.UserId), out var id)
            && Guid.TryParse(context.Principal?.FindFirstValue(UserClaims.SessionId), out var session))
        {
            var profile = await sessions.ProfileAsync(id, session, context.HttpContext.RequestAborted);
            if (profile is not null)
            {
                context.HttpContext.Items[typeof(AccountProfile)] = profile;
                return;
            }
        }
        context.Fail("Session expired.");
    }
}
