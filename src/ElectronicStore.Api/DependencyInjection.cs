using System.Text;
using System.Text.Json.Serialization;
using ElectronicStore.Api.Common;
using ElectronicStore.Api.ExceptionHandling;
using ElectronicStore.Api.Identity;
using ElectronicStore.Api.Service;
using ElectronicStore.Api.Services;
using ElectronicStore.Application.Abstractions.Auditing;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Infrastructure.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace ElectronicStore.Api;

public static class DependencyInjection
{
    public const string CorsPolicy = "OpenCorsPolicy";

    private const string BearerScheme = "Bearer";
    private const string GeminiBaseAddress = "https://generativelanguage.googleapis.com/v1/";

    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddControllers().AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            options.JsonSerializerOptions.WriteIndented = true;
            options.JsonSerializerOptions.AddDomainEnumConverters();
        });

        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
            context.ProblemDetails.Extensions.TryAdd("traceId", context.HttpContext.GetTraceId()));

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<IAuditContext, HttpAuditContext>();

        return services
            .AddSwagger()
            .AddJwtAuthentication()
            .AddSessionAndCors()
            .AddFeatureServices();
    }

    private static IServiceCollection AddSwagger(this IServiceCollection services)
    {
        var bearerReference = new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = BearerScheme }
        };

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "ElectronicStore API", Version = "v1" });
            options.AddSecurityDefinition(BearerScheme, new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter JWT token without 'Bearer ' prefix"
            });
            options.AddSecurityRequirement(new OpenApiSecurityRequirement { [bearerReference] = [] });
        });

        return services;
    }

    private static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
    {
        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtSettings>>((options, jwtSettings) =>
            {
                var jwt = jwtSettings.Value;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),
                    ClockSkew = TimeSpan.Zero
                };
            });

        return services;
    }

    private static IServiceCollection AddSessionAndCors(this IServiceCollection services)
    {
        services.AddDistributedMemoryCache();
        services.AddSession(options =>
        {
            options.IdleTimeout = TimeSpan.FromDays(3);
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
        });

        services.AddCors(options => options.AddPolicy(CorsPolicy, policy => policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod()));

        return services;
    }

    /// <summary>
    /// Services that still live in the API project. Each one moves to Infrastructure, behind an
    /// Application interface, when its module is migrated.
    /// </summary>
    private static IServiceCollection AddFeatureServices(this IServiceCollection services)
    {
        services.AddSingleton<GeminiService>();
        services.AddSingleton<QdrantService>();
        services.AddSingleton<QADataService>();
        services.AddScoped<HybridRagChatbotService>();
        services.AddScoped<IVectorSearchService, VectorSearchService>();
        services.AddScoped<TokenService>();
        services.AddScoped<EmailService>();

        services.AddHttpClient("Gemini", client => client.BaseAddress = new Uri(GeminiBaseAddress));

        return services;
    }
}
