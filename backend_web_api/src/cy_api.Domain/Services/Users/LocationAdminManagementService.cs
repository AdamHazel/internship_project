using cy_api.Domain.Interfaces.Auth0;
using cy_api.Domain.Interfaces.Users;
using cy_api.Domain.Models.Users;
using Microsoft.Extensions.Logging;

namespace cy_api.Domain.Services.Users;

/*
 * Orchestration service for LocationAdmin management
 * Coordinates Auth0 + Database operations
 */
public class LocationAdminManagementService : ILocationAdminManagementService
{
    private readonly IAuth0ManagementService _auth0Service;
    private readonly ILocationAdminsService _locationAdminsService;
    private readonly ILogger<LocationAdminManagementService> _logger;

    public LocationAdminManagementService(
        IAuth0ManagementService auth0Service,
        ILocationAdminsService locationAdminsService,
        ILogger<LocationAdminManagementService> logger)
    {
        _auth0Service = auth0Service;
        _locationAdminsService = locationAdminsService;
        _logger = logger;
    }

    public async Task<LocationAdmin> CreateLocationAdminAsync(
        string firstName,
        string lastName,
        string email,
        Guid locationId,
        string invitationResultUrl)
    {
        try
        {
            var fullName = $"{firstName} {lastName}";

            var auth0UserId = await _auth0Service.CreateUserAsync(
                email,
                fullName,
                null,
                new[] { "arcade:LocationAdmin" }
            );

            try
            {
                var admin = await _locationAdminsService.CreateLocationAdminAsync(
                    auth0UserId,
                    email,
                    locationId
                );

                await _auth0Service.CreatePasswordChangeTicketAsync(auth0UserId, invitationResultUrl);

                _logger.LogInformation(
                    "Created LocationAdmin {AdminId} with invitation sent to {Email}",
                    admin.Id, email);

                return admin;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database creation failed for Auth0 user {Auth0UserId}", auth0UserId);
                throw;
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to create LocationAdmin in Auth0");
            throw new InvalidOperationException("Failed to create admin in Auth0", ex);
        }
    }

    public async Task<LocationAdmin?> GetLocationAdminByIdAsync(Guid id)
    {
        return await _locationAdminsService.GetLocationAdminByIdAsync(id);
    }

    public async Task<IEnumerable<LocationAdmin>> GetAllLocationAdminsAsync()
    {
        return await _locationAdminsService.GetAllLocationAdminsAsync();
    }

    public async Task<LocationAdmin> UpdateLocationAdminAsync(
        Guid id,
        string? firstName,
        string? lastName,
        string? email,
        Guid? locationId,
        bool? isActive)
    {
        var admin = await _locationAdminsService.GetLocationAdminByIdAsync(id);
        if (admin == null)
            throw new InvalidOperationException($"LocationAdmin with ID {id} not found");

        try
        {
            if (firstName != null || lastName != null)
            {
                var currentName = admin.Email;
                var newFirstName = firstName ?? currentName.Split(' ').FirstOrDefault() ?? "";
                var newLastName = lastName ?? currentName.Split(' ').Skip(1).FirstOrDefault() ?? "";
                var fullName = $"{newFirstName} {newLastName}".Trim();

                await _auth0Service.UpdateUsernameAsync(admin.ExternalId, fullName);
            }

            var updatedAdmin = await _locationAdminsService.UpdateLocationAdminAsync(
                id, firstName, lastName, email, locationId, isActive);

            _logger.LogInformation("Updated LocationAdmin {AdminId}", id);

            return updatedAdmin;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to update LocationAdmin in Auth0");
            throw new InvalidOperationException("Failed to update admin in Auth0", ex);
        }
    }

    public async Task DeleteLocationAdminAsync(Guid id)
    {
        var admin = await _locationAdminsService.GetLocationAdminByIdAsync(id);
        if (admin == null)
            throw new InvalidOperationException($"LocationAdmin with ID {id} not found");

        try
        {
            await _auth0Service.DeleteUserAsync(admin.ExternalId);
            await _locationAdminsService.DeleteLocationAdminAsync(id);

            _logger.LogInformation("Deleted LocationAdmin {AdminId} from Auth0 and database", id);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to delete LocationAdmin from Auth0");
            throw new InvalidOperationException("Failed to delete admin from Auth0", ex);
        }
    }
}
