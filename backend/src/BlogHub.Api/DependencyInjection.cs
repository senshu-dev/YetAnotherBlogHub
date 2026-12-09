using BlogHub.Api.ExceptionHandlers;
using BlogHub.Infrastructure;
using BlogHub.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;

namespace BlogHub.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddApi(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);

        services.AddProblemDetails();
        services.AddExceptionHandler<NotFoundExceptionHandler>();
        services.AddExceptionHandler<ConflictExceptionHandler>();
        services.AddExceptionHandler<ValidationExceptionHandler>();
        services.AddExceptionHandler<GlobalExceptionHandler>();

        services.AddControllers();
        services.AddAuthorization();

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = configuration["Jwt:Authority"];
                options.Audience = configuration["Jwt:Audience"];
                options.RequireHttpsMetadata = false;
                options.MapInboundClaims = false;
            });

        var allowedOrigins = configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? [];

        services.AddCors(options => options.AddPolicy("Frontend", policy =>
        {
            if (allowedOrigins.Length > 0)
                policy.WithOrigins(allowedOrigins);

            policy.AllowAnyHeader().AllowAnyMethod();
        }));

        services.AddOutputCache(options =>
        {
            options.AddPolicy("articles", policy => policy
                .Expire(TimeSpan.FromMinutes(2))
                .SetVaryByQuery("page", "size", "search", "sortBy", "sortDirection")
                .Tag("articles"));

            options.AddPolicy("tags", policy => policy
                .Expire(TimeSpan.FromMinutes(5))
                .Tag("tags"));
        });

        var redisConnection = configuration.GetConnectionString("Redis");

        if (!string.IsNullOrWhiteSpace(redisConnection))
        {
            services.AddStackExchangeRedisOutputCache(options =>
            {
                options.Configuration = redisConnection;
                options.InstanceName = "bloghub:output:";
            });
        }

        services.AddHealthChecks()
            .AddDbContextCheck<BlogHubDbContext>("postgres");

        services.AddOpenApi();

        return services;
    }

    public static async Task ApplyMigrationsAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BlogHubDbContext>();

        var migrations = dbContext.Database.GetMigrations();

        if (migrations.Any())
            await dbContext.Database.MigrateAsync(cancellationToken);
        else
            await dbContext.Database.EnsureCreatedAsync(cancellationToken);
    }
}
