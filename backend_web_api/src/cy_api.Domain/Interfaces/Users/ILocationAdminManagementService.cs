using cy_api.Domain.Models.Users;

namespace cy_api.Domain.Interfaces.Users;

/*
 * Orchestration service for LocationAdmin management
 * Coordinates Auth0 + Database operations
 * Controllers should ONLY use this service
 */
public interface ILocationAdminManagementService
{
    /*
     * Creates LocationAdmin with invitation flow:
     * 1. Create in Auth0 without password
     * 2. Create in database
     * 3. Send invitation email
     */
    Task<LocationAdmin> CreateLocationAdminAsync(
        string firstName,
        string lastName,
        string email,
        Guid locationId,
        string invitationResultUrl);
    
    // Gets LocationAdmin by ID (database + Auth0 data)
    Task<LocationAdmin?> GetLocationAdminByIdAsync(Guid id);
    
    // Gets all LocationAdmins (database + Auth0 data)
    Task<IEnumerable<LocationAdmin>> GetAllLocationAdminsAsync();
    
    // Updates LocationAdmin in Auth0 + database
    Task<LocationAdmin> UpdateLocationAdminAsync(
        Guid id,
        string? firstName,
        string? lastName,
        string? email,
        Guid? locationId,
        bool? isActive);
    
    // Deletes LocationAdmin from Auth0 + database
    Task DeleteLocationAdminAsync(Guid id);
}
