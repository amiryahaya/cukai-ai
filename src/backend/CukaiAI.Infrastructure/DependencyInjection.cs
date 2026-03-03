using System.Text;
using CukaiAI.SharedKernel.Interfaces;
using CukaiAI.Infrastructure.Auth;
using CukaiAI.Infrastructure.Data;
using CukaiAI.Infrastructure.Embedding;
using CukaiAI.Infrastructure.HealthChecks;
using CukaiAI.Infrastructure.LLM;
using CukaiAI.Infrastructure.Extraction;
using CukaiAI.Infrastructure.Repositories;
using CukaiAI.Infrastructure.Export;
using CukaiAI.Infrastructure.Security;
using CukaiAI.Infrastructure.Storage;
using CukaiAI.Infrastructure.Usage;
using CukaiAI.Infrastructure.VectorStore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Qdrant.Client;
using StackExchange.Redis;

namespace CukaiAI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // PostgreSQL
        services.AddDbContext<CukaiDbContext>((sp, options) =>
        {
            var config = sp.GetRequiredService<IConfiguration>();
            options.UseNpgsql(config.GetConnectionString("PostgreSQL"));
        });

        // Redis — register IConnectionMultiplexer for atomic operations
        var redisConnectionString = configuration.GetConnectionString("Redis") ?? "localhost:6379";
        services.AddSingleton<IConnectionMultiplexer>(sp =>
            ConnectionMultiplexer.Connect(redisConnectionString));

        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = redisConnectionString;
            options.InstanceName = "CukaiAI:";
        });

        // Qdrant — lazy factory so tests can override config
        services.AddSingleton<QdrantClient>(sp =>
        {
            var config = sp.GetRequiredService<IConfiguration>();
            var host = config["Qdrant:Host"] ?? "localhost";
            var port = int.Parse(config["Qdrant:Port"] ?? "6334");
            var apiKey = config["Qdrant:ApiKey"];
            return string.IsNullOrWhiteSpace(apiKey)
                ? new QdrantClient(host, port)
                : new QdrantClient(host, port, apiKey: apiKey);
        });

        // Vector store
        services.AddSingleton<IVectorStore, QdrantVectorStore>();

        // Health checks — use factory overloads for testability
        services.AddHealthChecks()
            .AddNpgSql(sp =>
            {
                var config = sp.GetRequiredService<IConfiguration>();
                return config.GetConnectionString("PostgreSQL")!;
            }, name: "postgresql")
            .AddRedis(sp =>
            {
                var config = sp.GetRequiredService<IConfiguration>();
                return config.GetConnectionString("Redis")!;
            }, name: "redis")
            .AddCheck<QdrantHealthCheck>("qdrant");

        // Auth infrastructure
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddSingleton<ITokenStore, RedisTokenStore>();

        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IDocumentRepository, DocumentRepository>();

        // Document storage (local filesystem for dev — swap for S3 in production)
        services.AddSingleton<IDocumentStorage, LocalDocumentStorage>();

        // Document extraction — use ClaudeVisionExtractor when API key is configured
        var visionApiKey = configuration["Claude:ApiKey"];
        if (!string.IsNullOrWhiteSpace(visionApiKey) && configuration.GetValue<bool>("Claude:EnableVision"))
        {
            services.AddSingleton<IDocumentExtractor, ClaudeVisionExtractor>();
        }
        else
        {
            services.AddSingleton<IDocumentExtractor, StubDocumentExtractor>();
        }

        // EA form validation
        services.AddSingleton<IEAFormValidator, EAFormValidator>();

        // Embedding service (stub for now — swap for real embeddings later)
        services.AddSingleton<IEmbeddingService, StubEmbeddingService>();

        // LLM service — use ClaudeService when API key is configured, otherwise StubLlmService
        var claudeApiKey = configuration["Claude:ApiKey"];
        if (!string.IsNullOrWhiteSpace(claudeApiKey))
        {
            services.AddHttpClient<ILlmService, ClaudeService>();
        }
        else
        {
            services.AddSingleton<ILlmService, StubLlmService>();
        }

        // Health check service
        services.AddSingleton<IHealthCheckService, Infrastructure.Services.AppHealthCheckService>();

        // Subscription management + rate limiting (Sprint 8)
        services.AddScoped<IUsageTracker, RedisUsageTracker>();
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();

        // Security services (Sprint 9)
        services.AddSingleton<EncryptionService>();
        services.AddSingleton<IEncryptionService>(sp => sp.GetRequiredService<EncryptionService>());
        services.AddSingleton<IDataAnonymizer, DataAnonymizer>();

        // PDF export (Sprint 9)
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
        services.AddSingleton<IPdfExportService, PdfExportService>();

        // JWT authentication
        var jwtSecret = configuration["Jwt:Secret"]
            ?? throw new InvalidOperationException("Jwt:Secret is not configured.");
        var jwtIssuer = configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException("Jwt:Issuer is not configured.");
        var jwtAudience = configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException("Jwt:Audience is not configured.");

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,
                ValidateAudience = true,
                ValidAudience = jwtAudience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
        });

        services.AddAuthorization();

        return services;
    }
}
