
using cy_api.Domain.Interfaces.Users;
using cy_api.Domain.Interfaces.Locations;
using cy_api.Domain.Interfaces.Users;
using cy_api.Domain.Interfaces.Auth0;
using cy_api.Domain.Interfaces.Locations;
using cy_api.Domain.Interfaces.Users;
using cy_api.Infrastructure.Services.Auth0;
using cy_api.Infrastructure.Services.Locations;
using cy_api.Infrastructure.Services.Users;
using DomainServices = cy_api.Domain.Services.Users;
using Microsoft.Extensions.DependencyInjection;

namespace cy_api.Infrastructure.Extensions;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        
        // Singleton - Auth0 token is cached in memory with SemaphoreSlim (thread-safe)
        // Shared across all requests to reuse M2M access token until expiry
        services.AddSingleton<IAuth0ManagementService, Auth0ManagementService>();
        
        // Scoped - Uses DbContext which is scoped per HTTP request
        // New instance per request to avoid DbContext concurrency issues
        // services.AddScoped<IRegisteredUsersService, RegisteredUsersService>();
        // services.AddScoped<ICompanyAdminsService, CompanyAdminsService>();
        // services.AddScoped<ILocationAdminsService, LocationAdminsService>();
        // services.AddScoped<ILocationOperatorsService, LocationOperatorsService>();
        
        // Scoped - Orchestration services that coordinate Auth0 + Database operations
        // services.AddScoped<ICompanyAdminManagementService, DomainServices.CompanyAdminManagementService>();
        services.AddScoped<ILocationAdminManagementService, DomainServices.LocationAdminManagementService>();
        services.AddScoped<ILocationOperatorManagementService, DomainServices.LocationOperatorManagementService>();
        
        // Scoped - Uses DbContext which is scoped per HTTP request
        // services.AddScoped<ILocationsService, LocationsService>();
        
        return services;
    }
}