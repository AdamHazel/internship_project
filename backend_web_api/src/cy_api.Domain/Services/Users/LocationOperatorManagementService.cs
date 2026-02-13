using cy_api.Domain.Interfaces.Auth0;
using cy_api.Domain.Interfaces.Users;
using cy_api.Domain.Models.Users;
using Microsoft.Extensions.Logging;

namespace cy_api.Domain.Services.Users;

/*
 * Orchestration service for LocationOperator management
 * Coordinates Auth0 + Database operations
 */
public class LocationOperatorManagementService : ILocationOperatorManagementService
{
    private readonly IAuth0ManagementService _auth0Service;
    private readonly ILocationOperatorsService _locationOperatorsService;
    private readonly ILogger<LocationOperatorManagementService> _logger;

    public LocationOperatorManagementService(
        IAuth0ManagementService auth0Service,
        ILocationOperatorsService locationOperatorsService,
        ILogger<LocationOperatorManagementService> logger)
    {
        _auth0Service = auth0Service;
        _locationOperatorsService = locationOperatorsService;
        _logger = logger;
    }

    public async Task<LocationOperator> CreateLocationOperatorAsync(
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
                new[] { "arcade:LocationOperator" }
            );

            try
            {
                var operator_ = await _locationOperatorsService.CreateLocationOperatorAsync(
                    auth0UserId,
                    email,
                    locationId
                );

                await _auth0Service.CreatePasswordChangeTicketAsync(auth0UserId, invitationResultUrl);

                _logger.LogInformation(
                    "Created LocationOperator {OperatorId} with invitation sent to {Email}",
                    operator_.Id, email);

                return operator_;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database creation failed for Auth0 user {Auth0UserId}", auth0UserId);
                throw;
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to create LocationOperator in Auth0");
            throw new InvalidOperationException("Failed to create operator in Auth0", ex);
        }
    }

    public async Task<LocationOperator?> GetLocationOperatorByIdAsync(Guid id)
    {
        return await _locationOperatorsService.GetLocationOperatorByIdAsync(id);
    }

    public async Task<IEnumerable<LocationOperator>> GetAllLocationOperatorsAsync()
    {
        return await _locationOperatorsService.GetAllLocationOperatorsAsync();
    }

    public async Task<LocationOperator> UpdateLocationOperatorAsync(
        Guid id,
        string? firstName,
        string? lastName,
        string? email,
        Guid? locationId,
        bool? isActive)
    {
        var operator_ = await _locationOperatorsService.GetLocationOperatorByIdAsync(id);
        if (operator_ == null)
            throw new InvalidOperationException($"LocationOperator with ID {id} not found");

        try
        {
            if (firstName != null || lastName != null)
            {
                var currentName = operator_.Email;
                var newFirstName = firstName ?? currentName.Split(' ').FirstOrDefault() ?? "";
                var newLastName = lastName ?? currentName.Split(' ').Skip(1).FirstOrDefault() ?? "";
                var fullName = $"{newFirstName} {newLastName}".Trim();

                await _auth0Service.UpdateUsernameAsync(operator_.ExternalId, fullName);
            }

            var updatedOperator = await _locationOperatorsService.UpdateLocationOperatorAsync(
                id, firstName, lastName, email, locationId, isActive);

            _logger.LogInformation("Updated LocationOperator {OperatorId}", id);

            return updatedOperator;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to update LocationOperator in Auth0");
            throw new InvalidOperationException("Failed to update operator in Auth0", ex);
        }
    }

    public async Task DeleteLocationOperatorAsync(Guid id)
    {
        var operator_ = await _locationOperatorsService.GetLocationOperatorByIdAsync(id);
        if (operator_ == null)
            throw new InvalidOperationException($"LocationOperator with ID {id} not found");

        try
        {
            await _auth0Service.DeleteUserAsync(operator_.ExternalId);
            await _locationOperatorsService.DeleteLocationOperatorAsync(id);

            _logger.LogInformation("Deleted LocationOperator {OperatorId} from Auth0 and database", id);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to delete LocationOperator from Auth0");
            throw new InvalidOperationException("Failed to delete operator from Auth0", ex);
        }
    }
}
