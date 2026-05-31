using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using YFM.Application.Common.Interfaces;
using YFM.Application.Features.CodeReview.Interfaces;
using YFM.Domain.Interfaces.Repositories;
using YFM.Infrastructure.AI;
using YFM.Infrastructure.AI.Providers;
using YFM.Infrastructure.Identity;
using YFM.Infrastructure.Persistence;
using YFM.Infrastructure.Persistence.Repositories;
using YFM.Infrastructure.Services;

namespace YFM.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // PostgreSQL
        services.AddDbContext<AppDbContext>(opt =>
            opt.UseNpgsql(configuration.GetConnectionString("Default")));

        // 仓储
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        // 当前用户
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUserService>();

        // JWT
        var jwtSettings = configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()!;
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.AddScoped<JwtService>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opt =>
            {
                opt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                };
            });

        // AI 代码审查
        services.Configure<AiSettings>(configuration.GetSection(AiSettings.SectionName));
        services.AddSingleton<AiRuntimeKeyStore>();
        services.AddAiProviders(configuration);
        services.AddScoped<IAiReviewService, CodeReviewService>();

        return services;
    }

    /// <summary>根据 Ai:ActiveProvider 配置选择并注册 IAiProvider</summary>
    private static IServiceCollection AddAiProviders(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var activeProvider = configuration[$"{AiSettings.SectionName}:ActiveProvider"] ?? "DashScope";

        switch (activeProvider)
        {
            case "Ollama":
                var ollamaUrl = configuration[$"{AiSettings.SectionName}:Ollama:BaseUrl"]
                                ?? "http://localhost:11434";
                services.AddHttpClient<IAiProvider, OllamaProvider>(c =>
                    c.BaseAddress = new Uri(ollamaUrl));
                break;

            case "Claude":
                var claudeUrl = configuration[$"{AiSettings.SectionName}:Claude:BaseUrl"]
                                ?? "https://api.anthropic.com";
                services.AddHttpClient<IAiProvider, ClaudeProvider>(c =>
                    c.BaseAddress = new Uri(claudeUrl));
                break;

            // 默认 DashScope（阿里云百炼）
            default:
                var dashScopeUrl = configuration[$"{AiSettings.SectionName}:DashScope:BaseUrl"]
                                   ?? "https://dashscope.aliyuncs.com";
                services.AddHttpClient<IAiProvider, DashScopeProvider>(c =>
                    c.BaseAddress = new Uri(dashScopeUrl));
                break;
        }

        return services;
    }
}
