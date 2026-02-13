using cy_api.Domain.Models.Users;

namespace cy_api.Domain.Interfaces.Users;

/*
 * Orchestration service for LocationOperator management
 * Coordinates Auth0 + Database operations
 * Controllers should ONLY use this service
 */
public interface ILocationOperatorManagementService
{
    /*
     * Creates LocationOperator with invitation flow:
     * 1. Create in Auth0 without password
     * 2. Create in database
     * 3. Send invitation email
     */
    Task<LocationOperator> CreateLocationOperatorAsync(
        string firstName,
        string lastName,
        string email,
        Guid locationId,
        string invitationResultUrl);
    
    // Gets LocationOperator by ID (database + Auth0 data)
    Task<LocationOperator?> GetLocationOperatorByIdAsync(Guid id);
    
    // Gets all LocationOperators (database + Auth0 data)
    Task<IEnumerable<LocationOperator>> GetAllLocationOperatorsAsync();
    
    // Updates LocationOperator in Auth0 + database
    Task<LocationOperator> UpdateLocationOperatorAsync(
        Guid id,
        string? firstName,
        string? lastName,
        string? email,
        Guid? locationId,
        bool? isActive);
    
    // Deletes LocationOperator from Auth0 + database
    Task DeleteLocationOperatorAsync(Guid id);
}
