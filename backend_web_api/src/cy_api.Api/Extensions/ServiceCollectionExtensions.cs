using cy_api.Api.Extensions.ConfigurationClasses;
using cy_api.Api.Extensions.OptionsClasses;
using cy_api.Api.Services.Validators;
using cy_api.Domain.Interfaces.Auth0;
using cy_api.Domain.Interfaces.Companies;
using cy_api.Domain.Interfaces.Games;
using cy_api.Domain.Interfaces.PricePlans;
using cy_api.Domain.Interfaces.Users;
using cy_api.Domain.Interfaces.Users.SystemUsers;
using cy_api.Domain.Services.Companies;
using cy_api.Domain.Services.Games;
using cy_api.Domain.Services.PricePlans;
using cy_api.Domain.Services.Users;
using cy_api.Infrastructure.Data;
using cy_api.Infrastructure.Extensions;
using cy_api.Infrastructure.Services.Games;
using cy_api.Infrastructure.Services.PricePlans;
using cy_api.Infrastructure.Options;
using cy_api.Infrastructure.Services.Auth0;
using cy_api.Infrastructure.Services.Companies;
using cy_api.Infrastructure.Services.Users.SystemUser;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Http;


namespace cy_api.Api.Extensions;

public static class ServiceCollectionExtensions
{

// Register needed services for application.
    public static IServiceCollection AddArcadeServices(this IServiceCollection services, IConfiguration config)
    {
        services
            .ConfigureDbServices(config)
            .ConfigureAuthorizationServices(config)
            .RunHealthChecks()
            .AddDomainServices()
            .AddApiServices()
            .AddInfrastructureServices()
            .AddControllersAndCors(config)
            .AddAndConfigureOpenApiDocs(config)
            .AddSpaces(config);
        
        services.AddHttpClient();
        
        return services;
    }
    
// Register and configure DB services

    private static IServiceCollection ConfigureDbServices(this IServiceCollection services, IConfiguration config)
    {
        var cs = config.GetConnectionString("DefaultConnection")
                 ?? throw new InvalidOperationException("Connection string (DefaultConnection) is missing.");

        services.AddDbContext<ApplicationDbContext>(o => o.UseNpgsql(cs));
        services.AddNpgsqlDataSource(cs);
        
        return services;
    }
    
// Register and configure Authorization services

    private static IServiceCollection ConfigureAuthorizationServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddOptions<JwtSettings>()
            .Bind(config.GetSection("JwtSettings"))
            .Validate(s => !string.IsNullOrWhiteSpace(s.Authority), "Jwt Authority is missing.")
            .Validate(s => !string.IsNullOrWhiteSpace(s.Audience), "JWT audience is required")
            .Validate(s => !string.IsNullOrWhiteSpace(s.ClaimsUri), "JWT claims uri is required")
            .ValidateOnStart();
        
        services.AddOptions<Auth0ManagementSettings>()
            .Bind(config.GetSection("Auth0Management"))
            .Validate(s => !string.IsNullOrWhiteSpace(s.Domain), "Auth0 Domain is missing.")
            .Validate(s => !string.IsNullOrWhiteSpace(s.ClientId), "Auth0 ClientId is missing.")
            .Validate(s => !string.IsNullOrWhiteSpace(s.ClientSecret), "Auth0 ClientSecret is missing.")
            .Validate(s => !string.IsNullOrWhiteSpace(s.Audience), "Auth0 Audience is missing.")
            .ValidateOnStart();
        
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        services.ConfigureOptions<ConfigureJwtBearerFromAuth0>();
        
        return services;
    }
    
    private static IServiceCollection RunHealthChecks(this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddNpgSql(name: "ArcadeBackendDB", tags: new string[] { "ready" });
        
        return services;
    }

    // Adds domain services
    private static IServiceCollection AddDomainServices(this IServiceCollection services)
    {
        services.AddScoped<IPricePlanGenerationService, PricePlanGenerationService>();
        services.AddScoped<IGameCreationService, GameCreationService>();
        services.AddScoped<ICompanyCreationService, CompanyCreationService>();
        services.AddScoped<ISystemUserCreationService, SystemUserCreationService>();
        
        return services;
    }
    
    private static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<IPricePlanPersistanceService, PricePlanPersistanceService>();
        services.AddScoped<IGamePersistanceService, GamePersistanceService>();
        services.AddScoped<ICompanyPersistenceService, CompanyPersistenceService>();
        services.AddScoped<ICompanyAdminPersistenceService, CompanyAdminPersistenceService>();
        services.AddScoped<IAuth0ManagementService, Auth0ManagementService>();
        services.AddScoped<ISystemUserPersistenceService, SystemUserPersistenceService>();
        
        return services;
    }
    
    /// Adds Api services
    private static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        // services.AddValidatorsFromAssemblyContaining<AddGameFormSubmissionValidator>();
        services.AddValidatorsFromAssemblyContaining<EditPricePlanFormSubmissionValidator>();
        services.AddFluentValidationAutoValidation();
        
        return services;
    }
    

// Adds controllers and confifgures CORS policies
    private static IServiceCollection AddControllersAndCors(this IServiceCollection services, IConfiguration config)
    {
        services.AddControllers();

        var allowedOrigins = config["CorsAllowedOrigins"]?
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        services.AddCors(o =>
        {
            o.AddPolicy("DefaultCorsPolicy", policy =>
            {
                policy.AllowAnyHeader()
                    .AllowAnyMethod();

                if (allowedOrigins is { Length: > 0 })
                    policy.WithOrigins(allowedOrigins);
                else
                    policy.AllowAnyOrigin();   // OK for JWT-in-Authorization
            });
        });

        return services;
    }

    

// Configures OpenApi Documentation
   private static IServiceCollection AddAndConfigureOpenApiDocs(
    this IServiceCollection services,
    IConfiguration config)
    {
        services.AddOpenApi(o =>
        {
            // -------- DOCUMENT LEVEL --------
            o.AddDocumentTransformer((doc, context, cancellationToken) =>
            {
                // Use configured public server URL (proxy-safe, cloud-safe)
                var serverUrl = config["OpenApi:ServerUrl"];
                if (!string.IsNullOrWhiteSpace(serverUrl))
                {
                    doc.Servers = new List<OpenApiServer>
                    {
                        new() { Url = serverUrl }
                    };
                }

                doc.Components ??= new();
                doc.Components.SecuritySchemes ??= new Dictionary<string, OpenApiSecurityScheme>();

                doc.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "JWT Authorization header using the Bearer scheme (Auth0 Access Token).",
                    Name = "Authorization",
                    In = ParameterLocation.Header
                };

                return Task.CompletedTask;
            });

            // -------- OPERATION LEVEL --------
            o.AddOperationTransformer((op, ctx, cancellationToken) =>
            {
                // Skip if endpoint explicitly allows anonymous access
                var allowsAnonymous = ctx.Description.ActionDescriptor.EndpointMetadata
                    .OfType<AllowAnonymousAttribute>()
                    .Any();
                if (allowsAnonymous)
                    return Task.CompletedTask;

                // Apply only if authorization is required
                var requiresAuth = ctx.Description.ActionDescriptor.EndpointMetadata
                    .OfType<IAuthorizeData>()
                    .Any();
                if (!requiresAuth)
                    return Task.CompletedTask;

                // Document auth-related responses
                op.Responses.TryAdd("401", new OpenApiResponse { Description = "Unauthorized" });
                op.Responses.TryAdd("403", new OpenApiResponse { Description = "Forbidden" });

                op.Security ??= new List<OpenApiSecurityRequirement>();
                op.Security.Add(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });

                return Task.CompletedTask;
            });
        });

        return services;
    }


}