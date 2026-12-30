using System.Threading.RateLimiting;
using CompZona.Api.Data;
using CompZona.Api.Features.AdminAuth;
using CompZona.Api.Options;
using CompZona.Api.Features.Orders;
using CompZona.Api.Features.Catalog;
using CompZona.Api.Features.Carts;
using CompZona.Api.Features.Notifications;
using CompZona.Api.Features.Chat;
using CompZona.Api.Services;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Telegram.Bot;

namespace CompZona.Api.Hosting;

public static class ApiApplication
{
    public static WebApplication Build(string[] args, Action<IServiceCollection>? configureServices = null)
    {
        var builder = WebApplication.CreateBuilder(args);
        var config = builder.Configuration;
        var services = builder.Services;

        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        var connectionString = config.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("ConnectionStrings:DefaultConnection is required.");

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        services.AddOptions<CatalogLimits>().Bind(config.GetSection("CatalogLimits"))
            .Validate(limits => limits.MaxFacetProducts is >= 1 and <= 25000 && limits.MaxWorkbookRows is >= 1 and <= 25000)
            .ValidateOnStart();
        services.AddScoped<CatalogReader>();
        services.AddScoped<LegacyCatalogQueries>();
        services.AddScoped<CatalogWriter>();
        services.AddScoped<CatalogWorkbookImport>();
        services.AddScoped<CatalogWorkbookExport>();
        services.AddScoped<CheckoutService>();
        services.AddScoped<AdminOrderService>();
        services.AddScoped<GuestChat>();
        services.AddScoped<CartService>();
        services.AddScoped<NotificationQueue>();
        services.AddAdminAuthentication(config);
        AddTelegram(services, config);

        services.AddProblemDetails();
        services.AddControllers(options => options.Filters.Add<PersistenceErrors>());
        services.AddEndpointsApiExplorer();
        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            foreach (var proxy in config.GetSection("ForwardedHeaders:TrustedProxies").Get<string[]>() ?? [])
            {
                if (!System.Net.IPAddress.TryParse(proxy, out var address))
                    throw new InvalidOperationException("ForwardedHeaders:TrustedProxies must contain IP addresses.");
                options.KnownProxies.Add(address);
            }
        });

        var origins = config.GetSection("Cors:Origins").Get<string[]>() ?? [];
        if (builder.Environment.IsDevelopment() && origins.Length == 0)
            origins = ["http://localhost:5173", "http://127.0.0.1:5173", "http://localhost:5174", "http://127.0.0.1:5174"];

        services.AddCors(options => options.AddDefaultPolicy(policy =>
            policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            LimitPerAddress(options, ApiLimits.AdminLogin, 8, TimeSpan.FromMinutes(1));
            LimitPerAddress(options, ApiLimits.Cart, 120, TimeSpan.FromMinutes(1));
            LimitPerAddress(options, ApiLimits.Checkout, 15, TimeSpan.FromMinutes(1));
            LimitPerAddress(options, ApiLimits.CheckoutQuote, 60, TimeSpan.FromMinutes(1));
            LimitPerAddress(options, ApiLimits.ChatWrite, 30, TimeSpan.FromMinutes(1));
            LimitPerAddress(options, ApiLimits.ChatRead, 120, TimeSpan.FromMinutes(1));
            LimitPerAddress(options, ApiLimits.CatalogSearch, 120, TimeSpan.FromMinutes(1));
        });

        configureServices?.Invoke(services);
        var app = builder.Build();
        app.UseForwardedHeaders();
        if (!app.Environment.IsDevelopment())
            app.UseHsts();
        app.UseExceptionHandler();
        app.Use(async (context, next) =>
        {
            var loopback = context.Connection.RemoteIpAddress is { } address && System.Net.IPAddress.IsLoopback(address);
            var administrative = context.Request.Path.StartsWithSegments("/api/admin") || context.Request.Headers.ContainsKey("Authorization");
            if (!app.Environment.IsDevelopment() && !context.Request.IsHttps && !loopback && administrative)
            {
                await Results.Problem(statusCode: 426, title: "HTTPS is required for administrative access.").ExecuteAsync(context);
                return;
            }
            await next(context);
        });
        app.Use(async (context, next) =>
        {
            context.Response.Headers.XContentTypeOptions = "nosniff";
            context.Response.Headers.XFrameOptions = "DENY";
            context.Response.Headers.ContentSecurityPolicy = "default-src 'none'; frame-ancestors 'none'";
            context.Response.Headers["Referrer-Policy"] = "no-referrer";
            if (context.Request.Path.StartsWithSegments("/api/admin") || context.Request.Headers.ContainsKey("Authorization"))
                context.Response.Headers.CacheControl = "no-store";
            await next(context);
        });
        app.UseCors();
        var contentTypes = new FileExtensionContentTypeProvider();
        contentTypes.Mappings[".avif"] = "image/avif";
        contentTypes.Mappings[".heic"] = "image/heic";
        app.UseStaticFiles(new StaticFileOptions { ContentTypeProvider = contentTypes });
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapGet("/health", () => Results.Ok(new { ok = true, ts = DateTime.UtcNow }));
        app.MapControllers();
        return app;
    }

    public static async Task InitializeDatabaseAsync(WebApplication app, bool explicitMigration = false)
    {
        var migrate = app.Configuration.GetValue<bool>("APPLY_MIGRATIONS");
        var seed = app.Configuration.GetValue<bool>("APPLY_SEED");
        if (migrate && app.Environment.IsProduction() && !explicitMigration)
            throw new InvalidOperationException("Production migrations require the explicit --migrate operator command.");
        if (seed && !app.Environment.IsDevelopment())
            throw new InvalidOperationException("APPLY_SEED is available only in Development.");

        if (!migrate && !seed)
            return;

        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        // PostgreSQL keeps this advisory lock on the connection across migration transactions.
        const long migrationLock = 415893870218L;
        await db.Database.OpenConnectionAsync();
        try
        {
            await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_lock({migrationLock})");
            try
            {
                if (migrate)
                    await db.Database.MigrateAsync();
                if (seed)
                    await Seed.EnsureSeedAsync(db);
            }
            finally
            {
                await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_unlock({migrationLock})");
            }
        }
        finally
        {
            await db.Database.CloseConnectionAsync();
        }
    }

    private static void LimitPerAddress(RateLimiterOptions options, string policy, int permits, TimeSpan window)
    {
        options.AddPolicy(policy, context => RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permits,
                Window = window,
                QueueLimit = 0
            }));
    }

    private static void AddTelegram(IServiceCollection services, IConfiguration config)
    {
        services.Configure<TelegramOptions>(config.GetSection("Telegram"));
        services.Configure<TelegramChatOptions>(config.GetSection("TelegramChat"));
        services.AddHttpClient<ITelegramService, TelegramService>().RemoveAllLoggers();

        var chat = config.GetSection("TelegramChat").Get<TelegramChatOptions>();
        var order = config.GetSection("Telegram").Get<TelegramOptions>();
        if (chat?.Enabled == true || (!string.IsNullOrWhiteSpace(order?.BotToken) && !string.IsNullOrWhiteSpace(order.ChatId)))
            services.AddHostedService<NotificationWorker>();
        if (chat is not { Enabled: true })
            return;
        if (string.IsNullOrWhiteSpace(chat.BotToken) || chat.SupportChatId == 0)
            throw new InvalidOperationException("Enabled TelegramChat requires a bot token and support chat ID.");

        services.AddSingleton(sp => new TelegramBotClient(sp.GetRequiredService<IOptions<TelegramChatOptions>>().Value.BotToken));
        services.AddSingleton<ITelegramChatService, TelegramChatService>();
        services.AddSingleton<ITelegramUpdateSource, TelegramUpdateSource>();
        services.AddSingleton(sp => new TelegramPollingStore(
            config.GetConnectionString("DefaultConnection")!, sp.GetRequiredService<IOptions<TelegramChatOptions>>()));
        services.AddHostedService<TelegramPollingService>();
    }
}
