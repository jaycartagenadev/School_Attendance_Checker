using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Minio;
using SchoolAttendance.Domain.Common.Abstractions;
using SchoolAttendance.Domain.Services;
using SchoolAttendance.Infrastructure.Cache;
using SchoolAttendance.Infrastructure.Services;
using SchoolAttendance.Infrastructure.Settings;
using SchoolAttendance.Infrastructure.Storage;
using StackExchange.Redis;
using System.Text;

namespace SchoolAttendance.Infrastructure;

/// <summary>
/// Registers all Infrastructure layer dependencies into the DI container.
/// </summary>
public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Settings
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.Configure<MinioSettings>(configuration.GetSection(MinioSettings.SectionName));

        // Core HTTP services
        services.AddHttpContextAccessor();

        // Domain service implementations
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IClientIpService, ClientIpService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

        // Redis
        var redisConnectionString = configuration.GetConnectionString("Redis")
            ?? throw new InvalidOperationException("Redis connection string not configured.");
        services.AddSingleton<IConnectionMultiplexer>(_ =>
            ConnectionMultiplexer.Connect(redisConnectionString));
        services.AddScoped<ICacheService, RedisCacheService>();

        // MinIO
        var minioSettings = configuration.GetSection(MinioSettings.SectionName).Get<MinioSettings>()
            ?? throw new InvalidOperationException("MinIO settings not configured.");
        services.AddMinio(cfg =>
        {
            cfg.WithEndpoint(minioSettings.Endpoint)
               .WithCredentials(minioSettings.AccessKey, minioSettings.SecretKey)
               .WithSSL(minioSettings.UseSSL)
               .Build();
        });
        services.AddScoped<IStorageService, MinioStorageService>();

        // Hangfire - registered in API layer (requires Hangfire.AspNetCore)

        // JWT Authentication
        var jwtSettings = configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
            ?? throw new InvalidOperationException("JWT settings not configured.");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opts =>
            {
                opts.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtSettings.Audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddAuthorization();

        return services;
    }
}
