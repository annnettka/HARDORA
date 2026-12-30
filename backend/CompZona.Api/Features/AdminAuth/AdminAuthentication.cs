using System.Text;
using CompZona.Api.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace CompZona.Api.Features.AdminAuth;

internal static class AdminAuthentication
{
    public static void AddAdminAuthentication(this IServiceCollection services, IConfiguration config)
    {
        var jwt = config.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
        if (string.IsNullOrWhiteSpace(jwt.Key) || Encoding.UTF8.GetByteCount(jwt.Key) < 32 ||
            string.IsNullOrWhiteSpace(jwt.Issuer) || string.IsNullOrWhiteSpace(jwt.Audience) ||
            jwt.ExpiresMinutes is < 5 or > 30)
            throw new InvalidOperationException("JWT configuration requires a key of at least 32 UTF-8 bytes, issuer, audience and a lifetime of 5–30 minutes.");

        services.Configure<JwtOptions>(config.GetSection("Jwt"));
        services.AddIdentityCore<AdminUser>(options =>
        {
            // Preserve the former configuration account's Unicode/internal-space vocabulary.
            options.User.AllowedUserNameCharacters = string.Empty;
            options.Password.RequiredLength = 16;
            options.Password.RequiredUniqueChars = 6;
            options.Password.RequireDigit = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        }).AddEntityFrameworkStores<CompZona.Api.Data.AppDbContext>();
        services.Configure<PasswordHasherOptions>(options => options.IterationCount = AdminCredentials.HashIterations);
        services.AddScoped<AdminCredentials>();
        services.AddScoped<AdminProvisioning>();
        services.AddAuthentication(AdminCredentials.Scheme)
            .AddJwtBearer(AdminCredentials.Scheme, options =>
            {
                options.IncludeErrorDetails = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    IgnoreTrailingSlashWhenValidatingAudience = false,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = AdminCredentials.SigningKey(jwt),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    ValidateLifetime = true,
                    RequireSignedTokens = true,
                    RequireExpirationTime = true,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var credentials = context.HttpContext.RequestServices.GetRequiredService<AdminCredentials>();
                        if (!await credentials.IsSessionValidAsync(context.Principal!, context.HttpContext.RequestAborted))
                            context.Fail("Invalid administrative session.");
                    }
                };
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy(AdminCredentials.Role, policy => policy.AddAuthenticationSchemes(AdminCredentials.Scheme).RequireRole(AdminCredentials.Role));
            options.AddPolicy(AdminCredentials.OwnerRole, policy => policy.AddAuthenticationSchemes(AdminCredentials.Scheme).RequireRole(AdminCredentials.OwnerRole));
        });
    }
}
